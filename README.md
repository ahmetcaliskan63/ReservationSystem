                      OTICK - BİLET REZERVASYON SİSTEMİ

PROJE BİLGİLERİ

Proje Adı: OTICK - Otobüs Bilet Rezervasyon Sistemi
Geliştirme Ortamı: .NET Blazor WebAssembly
Dil: C#, Razor, HTML, CSS, JavaScript

--------------------------------------------------------------------------------
                        PROJE ÖZELLİKLERİ
--------------------------------------------------------------------------------

1. VERİ MODELLERİ:
   - Trip: Sefer bilgileri (Firma, Kalkış, Varış, Tarih, Fiyat, Otobüs Tipi, Koltuk Sayısı)
   - Seat: Koltuk bilgileri (Numara, Durum, Pozisyon, Yolcu bilgisi)
   - Passenger: Yolcu bilgileri (Ad, Soyad, E-posta, TC Kimlik No, Telefon) - DataAnnotations ile validasyonlu

2. SERVİSLER:
   - TripService: JSON dosyasından sefer verilerini asenkron okuma
   - LocalStorageService: Tarayıcı localStorage işlemleri (IJSRuntime ile)
   - ReservationStateService: Rezervasyon durumu yönetimi (Scoped Service)
     * Seçilen sefer, koltuklar ve yolcu bilgilerini saklama
     * Rezerve koltukları sefer bazında localStorage'da saklama
     * Sayfa yenileme durumunda verilerin korunması

3. BİLEŞENLER:
   - TripList: Sefer arama ve filtreleme (kalkış, varış, tarih)
   - SeatMap: Koltuk seçimi (dinamik düzen, her koltuk için yolcu formu)
   - BookingSummary: Rezervasyon özeti (fiyat hesaplamaları)
   - PassengerForm: Yolcu bilgileri formu (validasyonlu, her koltuk için ayrı)

4. SAYFALAR:
   - Home: Ana sayfa (sefer listesi ve filtreleme)
   - Checkout: Koltuk seçimi ve yolcu bilgileri sayfası
   - Payment: Ödeme sayfası ve rezervasyon tamamlama

5. ÖZELLİKLER:
   - Responsive tasarım (Mobil, Tablet, Desktop)
   - LocalStorage ile veri saklama ve sayfa yenileme desteği
   - Form validasyonu (DataAnnotations ile client-side validasyon)
   - Rezervasyon kodu üretimi (PNR formatı)
   - Dinamik koltuk düzeni (2+1 ve 2+2 otobüs tipleri)
   - Modern UI/UX tasarımı (Mavi tema, gradient arka planlar)
   - Her koltuk için ayrı yolcu bilgisi formu
   - Rezerve koltukların localStorage'da saklanması
   - Yazdırma özelliği (PDF için optimize edilmiş print stilleri)
   - Ödeme simülasyonu ve rezervasyon tamamlama akışı

--------------------------------------------------------------------------------
                          PROJE TEKNİK DETAYLARI
--------------------------------------------------------------------------------

KULLANILAN TEKNOLOJİLER:
- .NET Blazor WebAssembly
- C# 10.0
- Razor Components
- HTML5, CSS3 (Grid, Flexbox)
- JavaScript (IJSRuntime)
- LocalStorage API

KULLANILAN KÜTÜPHANELER:
- Microsoft.AspNetCore.Components.WebAssembly
- System.Net.Http.Json
- System.Text.Json

--------------------------------------------------------------------------------
                          PROJE ÖZETİ
--------------------------------------------------------------------------------

Bu proje, Blazor WebAssembly teknolojisi kullanılarak geliştirilmiş bir otobüs
bilet rezervasyon sistemidir. Kullanıcılar sefer arayabilir, koltuk seçebilir,
her koltuk için ayrı yolcu bilgilerini girebilir, ödeme yapabilir ve rezervasyon
tamamlayabilir. Tüm veriler tarayıcı localStorage'ında saklanarak sayfa yenilendiğinde
bile korunur. Rezerve koltuklar sefer bazında saklanarak aynı sefere tekrar girildiğinde
dolu olarak gösterilir.

Proje, modern web geliştirme prensipleri kullanılarak, responsive tasarım ile
mobil, tablet ve masaüstü cihazlarda sorunsuz çalışacak şekilde geliştirilmiştir.
Mavi tema ile tutarlı bir görsel kimlik oluşturulmuş, yazdırma özelliği ile PDF
olarak bilet alınabilmesi sağlanmıştır.
