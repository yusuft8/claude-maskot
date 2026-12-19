[English](README.md) · [Türkçe](README.tr.md)

<img src="docs/logo.png" alt="" width="96">

# Perch

Windows ekranının kenarında duran ve Claude Code'un ne yaptığını gösteren hareketli anime maskotu.

![Karakterler](docs/characters.png)

## Kurulum

1. [Son sürümden](../../releases/latest) **Perch-Setup.exe** dosyasını indirip çalıştır.
2. Limit barlarını istiyorsan "5 saatlik ve haftalık limitleri göster" kutusunu işaretli bırak.
3. Yeni bir Claude oturumu aç. Barlar ilk mesajından sonra dolar.

64 bit Windows 10 ya da 11 ve Claude Code (Claude masaüstü uygulamasında ya da terminalde) gerekir. Kurulum yönetici izni istemez.

Kurulum dosyası imzalı olmadığı için Windows "Windows bilgisayarınızı korudu" diyebilir. Projeye güveniyorsan **Ek bilgi → Yine de çalıştır** de ya da aşağıdaki gibi kendin derle.

## Neler yapar

- **Maskot:** Claude çalışırken düşünür, seni beklerken bekler, görev bitince kutlar. 22 karakter var, boyunu ayarlayabilirsin.
- **Limitler:** 5 saatlik ve haftalık limitin için iki bar ve sıfırlanma saatleri.
- **Sohbetler:** Açık oturumları ve durumlarını listeler. Tıkladığın sohbet Claude masaüstü uygulamasında açılır. Terminal oturumları listede görünür ama buradan açılamaz.
- **Sesler:** Biri görev bitince, biri soru ya da izin isteği gelince çalar. Kendi wav veya mp3 dosyanı kullanabilir ya da **Ses paketleri** bölümünden [peon-ping](https://github.com/PeonPing/peon-ping) listesindeki paketleri ekleyebilirsin. Her paket bir karttır: açabilir, sürükleyip sırasını değiştirebilir, seslerini favorilere ekleyebilirsin. Paketleri başkaları yapıyor, seslerini paylaşmadan önce paketin lisansına bak.
- **Claude teması:** Claude masaüstü uygulamasındaki Claude Code oturumlarına (Code sekmesi) yeni renkler ve yavaş hareket eden bir arka plan verir: Turuncu Claude, Gece mavisi, Orman (açık ve koyu) ya da Gün batımı (yalnızca koyu). Ayarlarda **Claude teması** bölümünden seç. Açık oturumlar birkaç saniye içinde değişir. Sohbet sekmesinde ve terminalde tema görünmez.

Taşımak için maskotu sürükle, ayarlar için çift tıkla, menü için sağ tıkla. Limitlere ya da sohbet başlığına tıklayınca o bölüm daralır. Uygulama Türkçe Windows'ta Türkçe, diğerlerinde İngilizce açılır.

## Gizlilik

Uygulama yalnızca **Ses paketleri** bölümünü açınca internete bağlanır: paket listesini `peonping.github.io` adresinden alır, eklediğin paketleri GitHub'dan indirir ve her birini listeye göre doğrular. Bunun dışında Claude Code'un `~/.claude/sessions` klasöründe tuttuğu oturum dosyalarını okur. `perch-limits` adlı küçük bir eklenti limit yüzdelerini `~/.claude/perch-usage.json` dosyasına yazar. İkinci eklenti `perch-theme`, seçtiğin temayı `~/.claude/perch-theme.json` dosyasından okur. Ayarların `~/.claude/perch` klasöründe durur.

Bu oturum dosyaları belgelenmiş bir arayüz değil. Bir Claude Code güncellemesi, bu uygulama da güncellenene kadar sohbet listesini bozabilir.

## Limit barları boşsa ya da tema değişmiyorsa

Kurulumdan sonra açtığın bir oturumda mesaj gönder. Yine değişmezse eklentileri PowerShell'de elle ekle:

```powershell
powershell -ExecutionPolicy Bypass -File "$env:LOCALAPPDATA\Programs\Perch\installer\plugin.ps1" install
```

Claude Maskot'tan yükselttiysen uygulama eski klasöründe kalır: bu yolda `Perch` yerine `Claude Maskot` yaz.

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

Perch, 1.0.2 sürümüne kadar Claude Maskot adını taşıyordu. Ayarların ve ses paketlerin ilk açılışta yeni klasöre taşınır.

Ücretsiz bir hayran projesidir. Anthropic ile bağlantısı yoktur ve onun tarafından onaylanmamıştır. Kod [MIT lisanslıdır](LICENSE). Lisans `app/pets` ve `docs` içindeki karakter görsellerini kapsamaz: karakter adları ve tasarımları hak sahiplerine aittir. Hak sahipleri bir karakterin kaldırılması için issue açabilir.
