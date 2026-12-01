using System;
using System.Collections.Generic;

namespace AkilliEvSimulatoru
{
    interface IAyarlanabilir
    {
        void AyarYap(int deger);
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

        public void Ac()
        {
            if (AcikMi == true)
            {
                Console.WriteLine(Ad + " zaten acik durumda.");
            }
            else
            {
                AcikMi = true;
                Console.WriteLine(Ad + " acildi.");
            }
        }

        public void Kapat()
        {
            if (AcikMi == false)
            {
                Console.WriteLine(Ad + " zaten kapali durumda.");
            }
            else
            {
                AcikMi = false;
                Console.WriteLine(Ad + " kapatildi.");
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

        public void AyarYap(int deger)
        {
            Parlaklik = deger;
            Console.WriteLine(Ad + " parlaklik: %" + Parlaklik);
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

        public void AyarYap(int deger)
        {
            HedefSicaklik = deger;
            Console.WriteLine(Ad + " hedef sicaklik: " + HedefSicaklik + " C");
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

    class Program
    {
        static void Main(string[] args)
        {
            List<Cihaz> cihazlar = new List<Cihaz>();

            cihazlar.Add(new Lamba(1, "Salon Lambasi"));
            cihazlar.Add(new Klima(2, "Salon Klimasi"));
            cihazlar.Add(new GuvenlikSistemi(3, "Giris Guvenlik"));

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
                    Console.WriteLine("\nEvdeki Cihazlar:");
                    foreach (Cihaz c in cihazlar)
                    {
                        c.BilgileriGoster();
                    }
                }
                else if (secim == "2")
                {
                    Console.Write("Cihaz ID girin: ");
                    int yeniId = Convert.ToInt32(Console.ReadLine());

                    bool varMi = false;
                    foreach (Cihaz c in cihazlar)
                    {
                        if (c.Kimlik == yeniId)
                        {
                            varMi = true;
                            break;
                        }
                    }

                    if (varMi == true)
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
                            cihazlar.Add(new Lamba(yeniId, yeniAd));
                            Console.WriteLine("Cihaz basariyla eklendi.");
                        }
                        else if (turSecim == 2)
                        {
                            cihazlar.Add(new Klima(yeniId, yeniAd));
                            Console.WriteLine("Cihaz basariyla eklendi.");
                        }
                        else if (turSecim == 3)
                        {
                            cihazlar.Add(new GuvenlikSistemi(yeniId, yeniAd));
                            Console.WriteLine("Cihaz basariyla eklendi.");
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

                    bool bulundu = false;
                    foreach (Cihaz c in cihazlar)
                    {
                        if (c.Kimlik == id)
                        {
                            c.Ac();
                            bulundu = true;
                            break;
                        }
                    }

                    if (bulundu == false)
                    {
                        Console.WriteLine("Hata: Bu ID'ye sahip cihaz bulunamadi!");
                    }
                }
                else if (secim == "4")
                {
                    Console.Write("Kapatilacak cihazin ID'sini girin: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    bool bulundu = false;
                    foreach (Cihaz c in cihazlar)
                    {
                        if (c.Kimlik == id)
                        {
                            c.Kapat();
                            bulundu = true;
                            break;
                        }
                    }

                    if (bulundu == false)
                    {
                        Console.WriteLine("Hata: Bu ID'ye sahip cihaz bulunamadi!");
                    }
                }
                else if (secim == "5")
                {
                    Console.Write("Ayar yapilacak cihazin ID'sini girin: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    bool bulundu = false;
                    foreach (Cihaz c in cihazlar)
                    {
                        if (c.Kimlik == id)
                        {
                            bulundu = true;
                            if (c is IAyarlanabilir)
                            {
                                Console.Write("Yeni degeri girin: ");
                                int yeniDeger = Convert.ToInt32(Console.ReadLine());
                                ((IAyarlanabilir)c).AyarYap(yeniDeger);
                            }
                            else
                            {
                                Console.WriteLine("Hata: Bu cihaz turu ayarlanabilir degildir!");
                            }
                            break;
                        }
                    }

                    if (bulundu == false)
                    {
                        Console.WriteLine("Hata: Bu ID'ye sahip cihaz bulunamadi!");
                    }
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
