using System;
using System.Collections.Generic;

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

    class CihazYoneticisi
    {
        private List<Cihaz> cihazlar;
        private IBildirimServisi bildirimServisi;

        public CihazYoneticisi(IBildirimServisi servis)
        {
            cihazlar = new List<Cihaz>();
            bildirimServisi = servis;

            cihazlar.Add(new Lamba(1, "Salon Lambasi"));
            cihazlar.Add(new Klima(2, "Salon Klimasi"));
            cihazlar.Add(new GuvenlikSistemi(3, "Giris Guvenlik"));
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
                bildirimServisi.BildirimGonder(yeniCihaz.Ad + " sisteme eklendi.");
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
                    bildirimServisi.BildirimGonder(c.Ad + " acildi.");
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
                    bildirimServisi.BildirimGonder(c.Ad + " kapatildi.");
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
            else
            {
                if (c is IAyarlanabilir)
                {
                    bool basarili = ((IAyarlanabilir)c).AyarYap(yeniDeger);
                    if (basarili == true)
                    {
                        if (c is Lamba)
                        {
                            bildirimServisi.BildirimGonder(c.Ad + " parlakligi %" + yeniDeger + " olarak ayarlandi.");
                        }
                        else if (c is Klima)
                        {
                            bildirimServisi.BildirimGonder(c.Ad + " " + yeniDeger + " dereceye ayarlandi.");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Hata: Bu cihaz turu ayarlanabilir degildir!");
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

            while (true)
            {
                Console.WriteLine("\n--- AKILLI EV MENUSU ---");
                Console.WriteLine("1- Cihazlari Listele");
                Console.WriteLine("2- Yeni Cihaz Ekle");
                Console.WriteLine("3- Cihaz Ac");
                Console.WriteLine("4- Cihaz Kapat");
                Console.WriteLine("5- Cihaz Ayarla");
                Console.WriteLine("0- Cikis");
                Console.Write("Seciminiz: ");
                string secim = Console.ReadLine();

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
        }
    }
}
