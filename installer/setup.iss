; Built by .github/workflows/release.yml:  ISCC /DAppVersion=1.0.0 installer\setup.iss
; Expects the published app in dist\app.
#ifndef AppVersion
  #define AppVersion "0.0.0"
#endif

[Setup]
AppId={{6E0C2C0B-7B0B-4C56-9E0B-5E0F4B1B7A21}
AppName=Claude Maskot
AppVersion={#AppVersion}
DefaultDirName={autopf}\Claude Maskot
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
; Asks to close a running mascot before its files are replaced or removed.
AppMutex=Local\ClaudeMaskot-v2
OutputDir=..\dist
OutputBaseFilename=ClaudeMaskot-Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
SetupIconFile=..\app\icon.ico
UninstallDisplayIcon={app}\ClaudeMaskot.exe

[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "tr"; MessagesFile: "compiler:Languages\Turkish.isl"

[CustomMessages]
en.Limits=Show the 5-hour and weekly limits (adds a small plugin to Claude Code)
tr.Limits=5 saatlik ve haftalık limitleri göster (Claude Code'a küçük bir eklenti ekler)
en.Startup=Start when Windows starts
tr.Startup=Windows açılınca başlat
en.PluginFailed=The mascot is installed, but the limits plugin could not be added. The limit bars stay empty until it is. See the README for how to add it by hand.
tr.PluginFailed=Maskot kuruldu ama limit eklentisi eklenemedi. Eklenene kadar limit barları boş kalır. Elle ekleme adımları README'de.

[Tasks]
Name: "limits"; Description: "{cm:Limits}"
Name: "startup"; Description: "{cm:Startup}"; Flags: unchecked
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; Flags: unchecked

[Files]
Source: "..\dist\app\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs
Source: "..\mod\*"; DestDir: "{app}\mod"; Excludes: "*.test.ts,types"; Flags: ignoreversion recursesubdirs
Source: "plugin.ps1"; DestDir: "{app}\installer"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\Claude Maskot"; Filename: "{app}\ClaudeMaskot.exe"
Name: "{autodesktop}\Claude Maskot"; Filename: "{app}\ClaudeMaskot.exe"; Tasks: desktopicon
Name: "{userstartup}\Claude Maskot"; Filename: "{app}\ClaudeMaskot.exe"; Tasks: startup

[Run]
Filename: "{app}\ClaudeMaskot.exe"; Description: "{cm:LaunchProgram,Claude Maskot}"; Flags: nowait postinstall skipifsilent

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
