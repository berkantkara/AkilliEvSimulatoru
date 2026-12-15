using System;
using System.Collections.Generic;
using System.IO;

namespace AkilliEvSimulatoru
{
    interface IAyarlanabilir
    {
        bool AyarYap(int deger);
    }

    interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    interface ISenaryo
    {
        string Ad { get; }
        void Calistir(List<Cihaz> cihazlar);
    }

    class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine("[BILDIRIM] " + mesaj);
        }
    }

    abstract class Cihaz
    {
        public int Kimlik { get; set; }
        public string Ad { get; set; }
        public bool AcikMi { get; set; }

        public Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        public bool Ac()
        {
            if (AcikMi == true)
            {
                Console.WriteLine(Ad + " zaten acik durumda.");
                return false;
            }
            else
            {
                AcikMi = true;
                return true;
            }
        }

        public bool Kapat()
        {
            if (AcikMi == false)
            {
                Console.WriteLine(Ad + " zaten kapali durumda.");
                return false;
            }
            else
            {
                AcikMi = false;
                return true;
            }
        }

        public virtual void BilgileriGoster()
        {
            string durum = "Kapali";
            if (AcikMi == true)
            {
                durum = "Acik";
            }

            Console.Write("ID: " + Kimlik + " | Ad: " + Ad + " | Durum: " + durum);
        }
    }

    class Lamba : Cihaz, IAyarlanabilir
    {
        private int parlaklik;

        public int Parlaklik
        {
            get { return parlaklik; }
            set
            {
                if (value >= 1 && value <= 100)
                {
                    parlaklik = value;
                }
                else
                {
                    Console.WriteLine("Hata: Parlaklik 1 ile 100 arasinda olmalidir!");
                }
            }
        }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            parlaklik = 50;
        }

        public bool AyarYap(int deger)
        {
            if (deger >= 1 && deger <= 100)
            {
                Parlaklik = deger;
                return true;
            }
            else
            {
                Console.WriteLine("Hata: Parlaklik 1 ile 100 arasinda olmalidir!");
                return false;
            }
        }

        public override void BilgileriGoster()
        {
            base.BilgileriGoster();
            Console.WriteLine(" | Tur: Lamba | Parlaklik: %" + Parlaklik);
        }
    }

    class Klima : Cihaz, IAyarlanabilir
    {
        private int hedefSicaklik;

        public int HedefSicaklik
        {
            get { return hedefSicaklik; }
            set
            {
                if (value >= 16 && value <= 30)
                {
                    hedefSicaklik = value;
                }
                else
                {
                    Console.WriteLine("Hata: Hedef sicaklik 16 ile 30 derece arasinda olmalidir!");
                }
            }
        }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            hedefSicaklik = 24;
        }

        public bool AyarYap(int deger)
        {
            if (deger >= 16 && deger <= 30)
            {
                HedefSicaklik = deger;
                return true;
            }
            else
            {
                Console.WriteLine("Hata: Hedef sicaklik 16 ile 30 derece arasinda olmalidir!");
                return false;
            }
        }

        public override void BilgileriGoster()
        {
            base.BilgileriGoster();
            Console.WriteLine(" | Tur: Klima | Hedef Sicaklik: " + HedefSicaklik + " C");
        }
    }

    class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public override void BilgileriGoster()
        {
            base.BilgileriGoster();
            Console.WriteLine(" | Tur: Guvenlik Sistemi");
        }
    }

    class EvdenCikisSenaryosu : ISenaryo
    {
        public string Ad
        {
            get { return "Evden Cikis Senaryosu"; }
        }

        public void Calistir(List<Cihaz> cihazlar)
        {
            foreach (Cihaz c in cihazlar)
            {
                if (c is Lamba)
                {
                    c.AcikMi = false;
                }
                else if (c is Klima)
                {
                    c.AcikMi = false;
                }
                else if (c is GuvenlikSistemi)
                {
                    c.AcikMi = true;
                }
            }
        }
    }

    class GeceSenaryosu : ISenaryo
    {
        public string Ad
        {
            get { return "Gece Senaryosu"; }
        }

        public void Calistir(List<Cihaz> cihazlar)
        {
            foreach (Cihaz c in cihazlar)
            {
                if (c is Lamba)
                {
                    c.AcikMi = false;
                }
                else if (c is Klima)
                {
                    c.AcikMi = true;
                    ((Klima)c).HedefSicaklik = 22;
                }
                else if (c is GuvenlikSistemi)
                {
                    c.AcikMi = true;
                }
            }
        }
    }

    class CihazYoneticisi
    {
        private List<Cihaz> cihazlar;
        private IBildirimServisi bildirimServisi;
        private string dosyaYolu = "islem_gecmisi.txt";

        public CihazYoneticisi(IBildirimServisi servis)
        {
            cihazlar = new List<Cihaz>();
            bildirimServisi = servis;

            cihazlar.Add(new Lamba(1, "Salon Lambasi"));
            cihazlar.Add(new Klima(2, "Salon Klimasi"));
            cihazlar.Add(new GuvenlikSistemi(3, "Giris Guvenlik"));
        }

        private void DosyayaKaydet(string islemMetni)
        {
            string satir = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + " - " + islemMetni + Environment.NewLine;
            File.AppendAllText(dosyaYolu, satir);
        }

        public Cihaz CihazBul(int kimlik)
        {
            foreach (Cihaz c in cihazlar)
            {
                if (c.Kimlik == kimlik)
                {
                    return c;
                }
            }
            return null;
        }

        public void CihazlariListele()
        {
            Console.WriteLine("\nEvdeki Cihazlar:");
            foreach (Cihaz c in cihazlar)
            {
                c.BilgileriGoster();
            }
        }

        public void CihazEkle(Cihaz yeniCihaz)
        {
            if (CihazBul(yeniCihaz.Kimlik) != null)
            {
                Console.WriteLine("Hata: Bu kimlik numarasina sahip bir cihaz zaten var!");
            }
            else
            {
                cihazlar.Add(yeniCihaz);
                string mesaj = yeniCihaz.Ad + " sisteme eklendi.";
                bildirimServisi.BildirimGonder(mesaj);
                DosyayaKaydet("Cihaz Ekleme: " + mesaj);
            }
        }

        public void CihazAc(int kimlik)
        {
            Cihaz c = CihazBul(kimlik);
            if (c == null)
            {
                Console.WriteLine("Hata: Bu ID'ye sahip cihaz bulunamadi!");
            }
            else
            {
                bool basarili = c.Ac();
                if (basarili == true)
                {
                    string mesaj = c.Ad + " acildi.";
                    bildirimServisi.BildirimGonder(mesaj);
                    DosyayaKaydet("Cihaz Acma: " + mesaj);
                }
            }
        }

        public void CihazKapat(int kimlik)
        {
            Cihaz c = CihazBul(kimlik);
            if (c == null)
            {
                Console.WriteLine("Hata: Bu ID'ye sahip cihaz bulunamadi!");
            }
            else
            {
                bool basarili = c.Kapat();
                if (basarili == true)
                {
                    string mesaj = c.Ad + " kapatildi.";
                    bildirimServisi.BildirimGonder(mesaj);
                    DosyayaKaydet("Cihaz Kapatma: " + mesaj);
                }
            }
        }

        public void CihazAyarla(int kimlik, int yeniDeger)
        {
            Cihaz c = CihazBul(kimlik);
            if (c == null)
            {
                Console.WriteLine("Hata: Bu ID'ye sahip cihaz bulunamadi!");
            }
            else if (c.AcikMi == false)
            {
                Console.WriteLine("Hata: Kapali cihaz ayarlanamaz, once cihazi aciniz!");
            }
            else
            {
                if (c is IAyarlanabilir)
                {
                    bool basarili = ((IAyarlanabilir)c).AyarYap(yeniDeger);
                    if (basarili == true)
                    {
                        string mesaj = "";
                        if (c is Lamba)
                        {
                            mesaj = c.Ad + " parlakligi %" + yeniDeger + " olarak ayarlandi.";
                        }
                        else if (c is Klima)
                        {
                            mesaj = c.Ad + " " + yeniDeger + " dereceye ayarlandi.";
                        }
                        bildirimServisi.BildirimGonder(mesaj);
                        DosyayaKaydet("Cihaz Ayarlama: " + mesaj);
                    }
                }
                else
                {
                    Console.WriteLine("Hata: Bu cihaz turu ayarlanabilir degildir!");
                }
            }
        }

        public void SenaryoCalistir(ISenaryo senaryo)
        {
            senaryo.Calistir(cihazlar);
            string mesaj = senaryo.Ad + " calistirildi.";
            bildirimServisi.BildirimGonder(mesaj);
            DosyayaKaydet("Senaryo Calistirma: " + mesaj);
        }

        public void IslemGecmisiniGoster()
        {
            if (File.Exists(dosyaYolu) == false)
            {
                Console.WriteLine("Henuz kayit bulunmamaktadir.");
            }
            else
            {
                Console.WriteLine("\n--- ISLEM GECMISI ---");
                string icerik = File.ReadAllText(dosyaYolu);
                Console.WriteLine(icerik);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

            List<ISenaryo> senaryolar = new List<ISenaryo>();
            senaryolar.Add(new EvdenCikisSenaryosu());
            senaryolar.Add(new GeceSenaryosu());

            while (true)
            {
                Console.WriteLine("\n--- AKILLI EV MENUSU ---");
                Console.WriteLine("1 - Cihazlari Listele");
                Console.WriteLine("2 - Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Ac");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla");
                Console.WriteLine("6 - Senaryo Calistir");
                Console.WriteLine("7 - Islem Gecmisini Goster");
                Console.WriteLine("0 - Cikis");
                Console.Write("Seciminiz: ");
                string secim = Console.ReadLine();

                try
                {
                    if (secim == "1")
                    {
                        yonetici.CihazlariListele();
                    }
                    else if (secim == "2")
                    {
                        Console.Write("Cihaz ID girin: ");
                        int yeniId = Convert.ToInt32(Console.ReadLine());

                        if (yonetici.CihazBul(yeniId) != null)
                        {
                            Console.WriteLine("Hata: Bu kimlik numarasina sahip bir cihaz zaten var!");
                        }
                        else
                        {
                            Console.Write("Cihaz Adi girin: ");
                            string yeniAd = Console.ReadLine();

                            Console.Write("Cihaz Turu secin (1: Lamba, 2: Klima, 3: Guvenlik Sistemi): ");
                            int turSecim = Convert.ToInt32(Console.ReadLine());

                            if (turSecim == 1)
                            {
                                yonetici.CihazEkle(new Lamba(yeniId, yeniAd));
                            }
                            else if (turSecim == 2)
                            {
                                yonetici.CihazEkle(new Klima(yeniId, yeniAd));
                            }
                            else if (turSecim == 3)
                            {
                                yonetici.CihazEkle(new GuvenlikSistemi(yeniId, yeniAd));
                            }
                            else
                            {
                                Console.WriteLine("Gecersiz cihaz turu sectiniz.");
                            }
                        }
                    }
                    else if (secim == "3")
                    {
                        Console.Write("Acilacak cihazin ID'sini girin: ");
                        int id = Convert.ToInt32(Console.ReadLine());
                        yonetici.CihazAc(id);
                    }
                    else if (secim == "4")
                    {
                        Console.Write("Kapatilacak cihazin ID'sini girin: ");
                        int id = Convert.ToInt32(Console.ReadLine());
                        yonetici.CihazKapat(id);
                    }
                    else if (secim == "5")
                    {
                        Console.Write("Ayar yapilacak cihazin ID'sini girin: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Yeni degeri girin: ");
                        int yeniDeger = Convert.ToInt32(Console.ReadLine());

                        yonetici.CihazAyarla(id, yeniDeger);
                    }
                    else if (secim == "6")
                    {
                        Console.WriteLine("\nMevcut Senaryolar:");
                        for (int i = 0; i < senaryolar.Count; i++)
                        {
                            Console.WriteLine((i + 1) + " - " + senaryolar[i].Ad);
                        }
                        Console.Write("Calistirilacak senaryoyu secin: ");
                        int senaryoSecim = Convert.ToInt32(Console.ReadLine());

                        if (senaryoSecim >= 1 && senaryoSecim <= senaryolar.Count)
                        {
                            yonetici.SenaryoCalistir(senaryolar[senaryoSecim - 1]);
                        }
                        else
                        {
                            Console.WriteLine("Hata: Gecersiz senaryo secimi!");
                        }
                    }
                    else if (secim == "7")
                    {
                        yonetici.IslemGecmisiniGoster();
                    }
                    else if (secim == "0")
                    {
                        Console.WriteLine("Programdan cikiliyor...");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Gecersiz secim yaptiniz.");
                    }
                }
                catch
                {
                    Console.WriteLine("Hata: Sayi beklenen yere gecersiz bir deger girdiniz!");
                }
            }
        }
    }
}
