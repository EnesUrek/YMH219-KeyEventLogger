# Key Event Logger (Eğitsel)

> Nesne Tabanlı Programlama (YMH 219) — Ek Uygulama Ödevi

Windows Forms ile klavye olaylarının (KeyDown / KeyUp) nasıl yakalandığını gösteren eğitsel bir uygulamadır. Uygulama **yalnızca kendi penceresi odaktayken** basılan tuşları, zaman bilgisiyle birlikte listeler ve istenirse `.txt` dosyasına kaydeder.

> **Güvenlik sınırı:** Bu proje gerçek bir keylogger değildir. Global keyboard hook, arka planda/gizli çalışma, otomatik başlatma, başka uygulamalardan veri toplama veya ağ üzerinden gönderim **yoktur**. Pencere odakta değilken hiçbir tuş kaydedilmez.

## Kullanılan Teknolojiler

- C# / .NET 8 (net8.0-windows)
- Windows Forms
- `KeyPreview`, `KeyDown`, `KeyUp` olayları
- `StreamWriter` ile dosya işlemleri
- Harici NuGet paketi kullanılmamıştır

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/EnesUrek/YMH219-KeyEventLogger.git`
2. `KeyEventLogger.sln` dosyasını Visual Studio 2022 (veya üstü) ile açın. **.NET 8 SDK** ve *.NET masaüstü geliştirme* iş yükü gereklidir.
3. NuGet paketleri ilk derlemede otomatik geri yüklenir (Restore).
4. `F5` ile çalıştırın. Komut satırından: `dotnet run --project KeyEventLogger`

## Temel Özellikler

- **Başlat / Durdur** butonları ile kayıt kontrolü
- Tuş adı + değiştirici tuşlar (Ctrl, Shift, Alt) ve milisaniyeli zaman bilgisi ListBox'ta gösterilir
- Kırmızı **● KAYIT AKTİF** / gri **■ KAYIT DURDURULDU** durum göstergesi
- Pencerenin odakta olup olmadığını gösteren bilgi satırı
- **Temizle** ile ekrandaki kayıtları silme
- **TXT Kaydet** ile kayıtları UTF-8 metin dosyasına kaydetme (hata kontrollü)
- İsteğe bağlı: KeyUp olaylarını da kaydetme
- İstatistik: toplam tuş basımı ve en sık basılan 5 tuş

## Proje Yapısı (Sınıflar)

| Dosya / Sınıf | Görevi |
|---|---|
| `Program.cs` | Uygulamanın giriş noktası |
| `MainForm.cs` | Arayüz, klavye ve buton olayları |
| `KeyLogger.cs` | Kayıt durumu, kayıt listesi, istatistik ve dosyaya kaydetme |
| `KeyLogEntry.cs` | Tek bir tuş olayının kaydı (zaman, olay türü, tuş) |

## Ekran Görüntüleri

![Uygulamanın başlangıç ekranı](screenshots/ekran1.png)

*Uygulamanın başlangıç ekranı*

![Zaman bilgisiyle kaydedilen tuş olayları ve istatistikler](screenshots/ekran2.png)

*Zaman bilgisiyle kaydedilen tuş olayları ve istatistikler*

## Bilinen Sınırlamalar / Geliştirme Notları

- Tab tuşu Windows tarafından odak değiştirmek için kullanıldığından listede görünmeyebilir.
- Kayıtlar yalnızca bellekte tutulur; kalıcı olması için TXT olarak kaydedilmelidir.
- Geliştirme fikri: kayıtları tarih/saat aralığına göre filtreleme.

## Öğrenci

**Mahmut Enes Ürek** — Öğrenci No: **250541050**
