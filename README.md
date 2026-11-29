# YMH219 Not Defteri

Notları JSON dosyasında kalıcı olarak saklayan Windows Forms not defteri uygulaması.

## Öğrenci
- Ad Soyad: **(Murat Baycan)**
- Öğrenci No: **(240541022)**

## Kullanılan Teknolojiler
- C#, .NET 10 (Windows Forms)
- System.Text.Json (serileştirme), System.IO (dosya işlemleri)
- Ek NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma
1. Depoyu klonlayın.
2. Proje dosyasını (`.sln`, `.slnx` veya `.csproj`) Visual Studio ile açın.
3. `F5` ile derleyip çalıştırın.

## Temel Özellikler
- Not ekleme, listeleme, düzenleme ve silme
- JSON dosyasına otomatik kaydetme ve açılışta yükleme
- Seçili notu `.txt` olarak dışa aktarma
- Oluşturma ve düzenleme tarihlerinin tutulması
- Bozuk dosyayı yedekleme, okuma/yazma hatalarında kullanıcıyı uyarma
- Kaydedilmemiş değişiklik ve silme onayı

Notlar `%AppData%\YMH219-NotepadApp\notlar.json` dosyasında saklanır.

## Ekran Görüntüleri
![Ana ekran](screenshots/ana-ekran.png)
![Dışa aktarma](screenshots/disa-aktar.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- İçerik düz metin olarak saklanır; zengin metin biçimlendirmesi korunmaz.
- Arama, kategori ve etiket desteği yoktur.
