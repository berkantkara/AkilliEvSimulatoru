Akıllı Ev Simülatörü

Projenin Amacı
Bu proje, bir evdeki lamba, klima ve güvenlik sistemi gibi farklı akıllı cihazların konsol üzerinden yönetilmesini simüle etmek amacıyla geliştirilmiştir. Kullanıcı cihazları tek tek kontrol edebildiği gibi hazır otomasyon senaryolarını çalıştırabilir ve yapılan tüm işlemleri kayıt altında tutabilir.

Temel Özellikler
Cihaz Yönetimi: Sisteme benzersiz ID ile yeni cihaz ekleme, mevcut cihazları listeleme, açma ve kapatma.
Cihaz Ayarları: Açık durumdaki lambaların parlaklığını (`%1 - %100`) ve klimaların hedef sıcaklığını (`16°C - 30°C`) değiştirme.
Bildirim Sistemi: Gerçekleşen başarılı işlemlerden sonra kullanıcıya anlık bildirim mesajı gösterme.
Otomasyon Senaryoları: Tek komutla birden fazla cihazın durumunu değiştiren *Evden Çıkış* ve *Gece* senaryolarını çalıştırma.
İşlem Geçmişi Kaydı: Yapılan tüm önemli işlemleri tarih-saat bilgisiyle `islem_gecmisi.txt` dosyasına kaydetme ve menüden geçmiş kayıtları görüntüleme.

Kullanılan OOP Kavramları
Abstraction : Tüm cihazların ortak özellikleri (`Kimlik`, `Ad`, `AcikMi`) ve ortak metotları `abstract class Cihaz` içerisinde tanımlandı.
Inheritance : `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları `Cihaz` ana sınıfından türetildi.
Encapsulation : Lamba parlaklığı ve klima sıcaklığı `private` değişkenlerde tutulup `get/set` bloklarıyla sınır kontrolünden geçirildi.
Polymorphism : `BilgileriGoster()` metodu alt sınıflarda `override` edildi; farklı cihaz türleri `List<Cihaz>` içinde, senaryolar ise `ISenaryo` arayüzü üzerinden tek tip olarak yönetildi.

 Kullanılan SOLID Prensipleri
Single Responsibility : Menü akışı `Program` sınıfında, cihaz operasyonları ve dosya kaydı `CihazYoneticisi` sınıfında, bildirim yazdırma `KonsolBildirimServisi` sınıfında, senaryo kuralları ise kendi senaryo sınıflarında tutuldu.
Open/Closed : Yeni bir cihaz türü, bildirim servisi veya senaryo eklenmek istendiğinde mevcut yönetici kodunu değiştirmeden sisteme yeni sınıf eklenebilmesi sağlandı.
Liskov Substitution : `Cihaz` sınıfından türeyen tüm alt sınıflar `Cihaz` referansı yerine sorunsuz bir şekilde kullanıldı.
Interface Segregation : Ayar yapabilme (`IAyarlanabilir`), bildirim gönderme (`IBildirimServisi`) ve senaryo çalıştırma (`ISenaryo`) davranışları ayrı arayüzlere bölünerek gereksiz metot implementasyonları önlendi.
Dependency Inversion : `CihazYoneticisi`, somut `KonsolBildirimServisi` sınıfına değil soyut `IBildirimServisi` arayüzüne bağımlı hale getirildi ve servis constructor üzerinden dışarıdan verildi.

Programın Çalıştırılması
1. Bilgisayarda .NET SDK kurulu olduğundan emin olun.
2. Proje klasöründe terminali açın ve `dotnet run` komutunu çalıştırın.
3. Konsolda açılan menüden `1` ile `7` arasındaki işlem numaralarını girerek uygulamayı kullanabilirsiniz.
