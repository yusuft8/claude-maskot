[English](README.md) · [Türkçe](README.tr.md)

<img src="docs/logo.png" alt="" width="96">

# Claude Maskot

Windows ekranının kenarında duran ve Claude Code'un ne yaptığını gösteren hareketli anime maskotu.

![Karakterler](docs/characters.png)

## Kurulum

1. [Son sürümden](../../releases/latest) **ClaudeMaskot-Setup.exe** dosyasını indirip çalıştır.
2. Limit barlarını istiyorsan "5 saatlik ve haftalık limitleri göster" kutusunu işaretli bırak.
3. Yeni bir Claude oturumu aç. Barlar ilk mesajından sonra dolar.

64 bit Windows 10 ya da 11 ve Claude Code (Claude masaüstü uygulamasında ya da terminalde) gerekir. Kurulum yönetici izni istemez.

Kurulum dosyası imzalı olmadığı için Windows "Windows bilgisayarınızı korudu" diyebilir. Projeye güveniyorsan **Ek bilgi → Yine de çalıştır** de ya da aşağıdaki gibi kendin derle.

## Neler yapar

- **Maskot:** Claude çalışırken düşünür, seni beklerken bekler, görev bitince kutlar. 22 karakter var, boyunu ayarlayabilirsin.
- **Limitler:** 5 saatlik ve haftalık limitin için iki bar ve sıfırlanma saatleri.
- **Sohbetler:** Açık oturumları ve durumlarını listeler. Tıkladığın sohbet Claude masaüstü uygulamasında açılır. Terminal oturumları listede görünür ama buradan açılamaz.
- **Sesler:** Biri görev bitince, biri soru ya da izin isteği gelince çalar. Kendi wav veya mp3 dosyanı kullanabilir ya da **Ses paketleri** bölümünden [peon-ping](https://github.com/PeonPing/peon-ping) listesindeki paketleri ekleyebilirsin. Her paket bir karttır: açabilir, sürükleyip sırasını değiştirebilir, seslerini favorilere ekleyebilirsin. Paketleri başkaları yapıyor, seslerini paylaşmadan önce paketin lisansına bak.

Taşımak için maskotu sürükle, ayarlar için çift tıkla, menü için sağ tıkla. Limitlere ya da sohbet başlığına tıklayınca o bölüm daralır. Uygulama Türkçe Windows'ta Türkçe, diğerlerinde İngilizce açılır.

## Gizlilik

Uygulama yalnızca **Ses paketleri** bölümünü açınca internete bağlanır: paket listesini `peonping.github.io` adresinden alır, eklediğin paketleri GitHub'dan indirir ve her birini listeye göre doğrular. Bunun dışında Claude Code'un `~/.claude/sessions` klasöründe tuttuğu oturum dosyalarını okur. `maskot-kopru` adlı küçük bir eklenti limit yüzdelerini `~/.claude/maskot-usage.json` dosyasına yazar. Ayarların `~/.claude/maskot` klasöründe durur.

Bu oturum dosyaları belgelenmiş bir arayüz değil. Bir Claude Code güncellemesi, bu uygulama da güncellenene kadar sohbet listesini bozabilir.

## Limit barları boşsa

Kurulumdan sonra açtığın bir oturumda mesaj gönder. Yine boş kalırsa eklentiyi PowerShell'de elle ekle:

```powershell
powershell -ExecutionPolicy Bypass -File "$env:LOCALAPPDATA\Programs\Claude Maskot\installer\plugin.ps1" install
```

## Kaynaktan derleme

[.NET 9 SDK](https://dotnet.microsoft.com/download) kuruluyken:

```powershell
dotnet run --project app -c Release
```

```powershell
powershell -ExecutionPolicy Bypass -File installer\plugin.ps1 install
```

`v1.0.0` gibi bir etiket gönderince GitHub Actions kurulum dosyasını derleyip sürümü yayınlar.

## Hakkında

Ücretsiz bir hayran projesidir. Anthropic ile bağlantısı yoktur ve onun tarafından onaylanmamıştır. Kod [MIT lisanslıdır](LICENSE). Lisans `app/pets` ve `docs` içindeki karakter görsellerini kapsamaz: karakter adları ve tasarımları hak sahiplerine aittir. Hak sahipleri bir karakterin kaldırılması için issue açabilir.
