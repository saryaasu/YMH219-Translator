# YMH219 - Çok Dilli Sözlük ve Çeviri Uygulaması

C# ve .NET Windows Forms kullanılarak geliştirilmiş, asenkron HTTP isteği (`HttpClient` + `async/await`) ile çeviri servisine bağlanan ve dönen JSON yanıtını `System.Text.Json` ile ayrıştırarak çeviri metni, durum bildirimleri ve geçmiş yönetimi sunan masaüstü uygulamasıdır. Nesne Tabanlı Programlama (YMH 219) ek uygulama ödevi kapsamında hazırlanmıştır.

## Kullanılan Teknolojiler ve NuGet Paketleri
- C#
- .NET (`net10.0-windows`, Windows Forms)
- `System.Net.Http.HttpClient`
- `System.Text.Json`
- Çeviri Servisi: MyMemory Translation API (ücretsiz / API anahtarı gerektirmeyen uç nokta)
- Visual Studio

## Kurulum ve Çalıştırma Adımları
1. Depoyu klonla: `git clone https://github.com/saryaasu/YMH219-Translator.git`
2. Çözüm veya proje dosyasını (`.sln` / `.slnx` / `.csproj`) Visual Studio ile aç
3. **F5** ile derleyip çalıştır (aktif internet bağlantısı gereklidir)

## Uygulamanın Temel Özellikleri
- **Dil Seçimi ve Metin Girişi:** Kaynak ve hedef dili hazır listeden seçme, dilleri tek tuşla değiştirme ve çevrilecek metni girme
- **Asenkron Çeviri ve JSON Çözümleme:** `HttpClient` ve `async/await` ile arayüzü dondurmadan API'ye istek gönderme ve `System.Text.Json` ile çevrilen metni ekranda gösterme
- **Durum ve Hata Yönetimi:** İnternet bağlantısı olmadığında, istek zaman aşımına uğradığında veya boş/hatalı girdi verildiğinde uygulama kapanmadan anlaşılır durum/uyarı mesajı gösterme
- **Çeviri Geçmişi ve Kaydetme:** Yapılan çevirileri listede tutma, seçilen kaydı tekrar yükleme ve geçmişi `.txt` dosyasına kaydetme
- **Nesne Tabanlı Yapı:** Çeviri ve JSON ayrıştırma işlemleri `CeviriServisi`, `DilSecenegi` ve `CeviriKaydi` yapıları ile `Form1` arayüz sınıfı üzerinden düzenlenmiştir

## Ekran Görüntüleri

### Başlangıç Ekranı
![Başlangıç Ekranı](screenshots/baslangic.png)

### Çeviri Sonucu ve Geçmiş
![Çeviri Ekranı](screenshots/ceviri_sonucu.png)

### Çevrimdışı / Hata Durumu
![Hata Durumu Ekranı](screenshots/hata_durumu.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Uygulama çeviri işlemi için aktif internet bağlantısına ve harici API yanıt hızına bağlıdır
- Ücretsiz genel çeviri API'lerinde yoğunluk veya günlük istek sınırları nedeniyle nadiren gecikme ya da kota uyarısı görülebilir
- İleride sesli okutma (Text-to-Speech) veya farklı çeviri sağlayıcı desteği eklenebilir

## Öğrenci
Sarya Su Toğyıldız - 250542024