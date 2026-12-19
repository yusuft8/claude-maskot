; Built by .github/workflows/release.yml:  ISCC /DAppVersion=1.0.0 installer\setup.iss
; Expects the published app in dist\app.
#ifndef AppVersion
  #define AppVersion "0.0.0"
#endif

[Setup]
AppId={{6E0C2C0B-7B0B-4C56-9E0B-5E0F4B1B7A21}
AppName=Perch
AppVersion={#AppVersion}
; An upgrade from Claude Maskot keeps its folder: Inno reuses the folder of the same AppId.
DefaultDirName={autopf}\Perch
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
; Asks to close a running mascot before its files are replaced or removed; the second name is the one
; it had as Claude Maskot.
AppMutex=Local\Perch-v1,Local\ClaudeMaskot-v2
OutputDir=..\dist
OutputBaseFilename=Perch-Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
SetupIconFile=..\app\icon.ico
UninstallDisplayIcon={app}\Perch.exe

[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "tr"; MessagesFile: "compiler:Languages\Turkish.isl"

[CustomMessages]
en.Limits=Show the 5-hour and weekly limits and allow Claude themes (adds two small plugins to Claude Code)
tr.Limits=5 saatlik ve haftalık limitleri göster, Claude temalarını aç (Claude Code'a iki küçük eklenti ekler)
en.Startup=Start when Windows starts
tr.Startup=Windows açılınca başlat
en.PluginFailed=Perch is installed, but its Claude Code plugins could not be added. The limit bars stay empty and Claude themes do nothing until they are. See the README for how to add them by hand.
tr.PluginFailed=Perch kuruldu ama Claude Code eklentileri eklenemedi. Eklenene kadar limit barları boş kalır, Claude temaları çalışmaz. Elle ekleme adımları README'de.

[Tasks]
Name: "limits"; Description: "{cm:Limits}"
Name: "startup"; Description: "{cm:Startup}"; Flags: unchecked
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; Flags: unchecked

[Files]
Source: "..\dist\app\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs
Source: "..\mod\*"; DestDir: "{app}\mod"; Excludes: "*.test.ts,types"; Flags: ignoreversion recursesubdirs
Source: "plugin.ps1"; DestDir: "{app}\installer"; Flags: ignoreversion

; What Claude Maskot left: its exe, which the old shortcuts would still start beside Perch, those
; shortcuts, and the folder of its limits plugin (now mod\limits).
[InstallDelete]
Type: files; Name: "{app}\ClaudeMaskot.exe"
Type: files; Name: "{app}\ClaudeMaskot.dll"
Type: files; Name: "{app}\ClaudeMaskot.deps.json"
Type: files; Name: "{app}\ClaudeMaskot.runtimeconfig.json"
Type: filesandordirs; Name: "{app}\mod\plugin"
Type: files; Name: "{autoprograms}\Claude Maskot.lnk"
Type: files; Name: "{autodesktop}\Claude Maskot.lnk"
Type: files; Name: "{userstartup}\Claude Maskot.lnk"

[Icons]
Name: "{autoprograms}\Perch"; Filename: "{app}\Perch.exe"
Name: "{autodesktop}\Perch"; Filename: "{app}\Perch.exe"; Tasks: desktopicon
Name: "{userstartup}\Perch"; Filename: "{app}\Perch.exe"; Tasks: startup

[Run]
Filename: "{app}\Perch.exe"; Description: "{cm:LaunchProgram,Perch}"; Flags: nowait postinstall skipifsilent

[UninstallRun]
Filename: "powershell.exe"; Parameters: "-NoProfile -ExecutionPolicy Bypass -File ""{app}\installer\plugin.ps1"" uninstall"; Flags: runhidden; RunOnceId: "RemovePlugin"; Tasks: limits

[Code]
procedure CurStepChanged(CurStep: TSetupStep);
var
  Code: Integer;
begin
  if (CurStep = ssPostInstall) and WizardIsTaskSelected('limits') then
    if not Exec('powershell.exe', '-NoProfile -ExecutionPolicy Bypass -File "' + ExpandConstant('{app}\installer\plugin.ps1') + '" install',
                '', SW_HIDE, ewWaitUntilTerminated, Code) or (Code <> 0) then
      SuppressibleMsgBox(CustomMessage('PluginFailed'), mbInformation, MB_OK, IDOK);
end;
