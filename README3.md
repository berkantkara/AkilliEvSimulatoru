1. CihazYoneticisi neden oluşturuldu ?
Menü işlemleri ile cihazların iş mantığını birbirinden ayırmak için oluşturuldu. Cihaz listesini tutma, arama, ekleme, açma, kapatma ve ayarlama gibi tüm yönetim sorumlulukları tek bir sınıfta toplanarak `Program` sınıfının sadece kullanıcı arayüzü ile ilgilenmesi sağlandı.

2. CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir ?
İleride konsol yerine SMS, e-posta veya mobil bildirim gibi farklı bildirim yöntemleri eklendiğinde `CihazYoneticisi` sınıfının kodunu değiştirmemek için doğrudan somut bir sınıfa değil, `IBildirimServisi` arayüzüne bağımlı hale getirilmiştir.

3. Bildirim servisi neden constructor üzerinden verilmektedir ?
Bağımlılık Enjeksiyonu uygulamak için constructor üzerinden verilmektedir. Bu sayede `CihazYoneticisi` kendi içinde `new KonsolBildirimServisi()` oluşturmak zorunda kalmaz; kullanılacak bildirim yöntemi dışarıdan esnek bir şekilde belirlenebilir.

4. Kullanılan SOLID Prensipleri ve Kullanım Amaçları

Single Responsibility Principle (Tek Sorumluluk Prensibi): `Program` sınıfı yalnızca menü akışından, `CihazYoneticisi` cihaz operasyonlarından, alt sınıflar (`Lamba`, `Klima`, `GuvenlikSistemi`) kendi durumlarından ve `KonsolBildirimServisi` yalnızca bildirim yazdırmaktan sorumludur.
Open/Closed Principle (Açık/Kapalı Prensibi): Sisteme yeni bir cihaz türü veya yeni bir bildirim servisi (örneğin `SmsBildirimServisi`) eklenmek istendiğinde mevcut `CihazYoneticisi` kodunda değişiklik yapmaya gerek kalmadan yeni sınıf eklenerek sistem genişletilebilir.
Liskov Substitution Principle (Liskov Yerine Geçme Prensibi): `Cihaz` sınıfından türeyen `Lamba`, `Klima` ve `GuvenlikSistemi` nesneleri, ana sınıf olan `Cihaz` referansı üzerinden (`List<Cihaz>`) sorunsuz bir şekilde bir arada yönetilebilmektedir.
Interface Segregation Principle (Arayüz Ayrımı Prensibi):Ayar yapma özelliği tüm cihazları zorlamak yerine yalnızca `IAyarlanabilir` arayüzüne ayrılmış, böylece ayar gerektirmeyen `GuvenlikSistemi` gereksiz metotları implemente etmek zorunda kalmamıştır.
Dependency Inversion Principle (Bağımlılıkların Tersine Çevrilmesi Prensibi):Üst seviye modül olan `CihazYoneticisi`, alt seviye somut sınıf olan `KonsolBildirimServisi`'ne değil, soyut bir yapı olan `IBildirimServisi` arayüzüne bağımlıdır.
