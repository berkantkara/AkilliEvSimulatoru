Hafta 4 - Otomasyon Senaryoları ve Dosya Kaydı

Bu haftada eklenen özellikler:
Otomasyon Senaryoları (`ISenaryo`): Tek tek cihaz kontrolü yerine birden fazla cihazın durumunu tek komutla değiştiren `EvdenCikisSenaryosu` ve `GeceSenaryosu` sınıfları oluşturuldu. Program, senaryoları somut sınıflara bağımlı olmadan `ISenaryo` arayüzü üzerinden çalıştırır.
Kalıcı İşlem Geçmişi (`islem_gecmisi.txt`): Cihaz ekleme, açma, kapatma, ayarlama ve senaryo çalıştırma işlemleri tarih-saat bilgisiyle `islem_gecmisi.txt` dosyasının sonuna eklenir ve program yeniden başlatıldığında önceki kayıtlar korunur.
Geçmiş Görüntüleme ve Hata Yönetimi: Menüden işlem geçmişi okunabilir hale getirildi; dosya henüz oluşmamışsa veya sayı yerine metin girilmesi, kapalı cihazın ayarlanmaya çalışılması, geçersiz ID/senaryo seçimi gibi hatalı durumlarda programın çökmeden çalışmaya devam etmesi sağlandı.

4. Haftada Kullanılan OOP ve SOLID Yapıları:
Polymorphism (Çok Biçimlilik) & Open/Closed Principle: Farklı senaryolar `List<ISenaryo>` içinde tutulup tek bir `Calistir()` metoduyla yönetildi; yeni bir senaryo eklendiğinde `Program` veya `CihazYoneticisi` kodunu değiştirmeye gerek kalmadı.
Interface Segregation Principle: Senaryo davranışı yalnızca `ISenaryo` arayüzü altında toplanarak diğer sınıflardan ayrıştırıldı.
