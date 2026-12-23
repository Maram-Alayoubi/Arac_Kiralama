using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace AracKiralama
{
    public static class Veri
    {
        public static Depo<Arac> Araclar { get; } = new Depo<Arac>();
        public static KiralamaServisi Servis { get; } = new KiralamaServisi();

        private static readonly string klasor = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AracKiralama");
        private static readonly string aracDosyasi = Path.Combine(klasor, "araclar.txt");
        private static readonly string kiralamaDosyasi = Path.Combine(klasor, "kiralamalar.txt");

        private static bool yuklendi;
        private static bool yuklemeHatasi;

        public static string PlakaSade(string plaka)
        {
            return plaka.Replace(" ", "").ToUpperInvariant();
        }

        public static void OrnekKayitlariYukle()
        {
            if (yuklendi) return;
            yuklendi = true;

            if (File.Exists(aracDosyasi))
            {
                DosyadanYukle();
            }
            else
            {
                AraclariYukle();
                KiralamalariYukle();
                Kaydet();
            }
        }

        public static void Kaydet()
        {
            if (yuklemeHatasi)
            {
                MessageBox.Show("Kayıt dosyası okunamadığı için üzerine yazılmadı.");
                return;
            }

            try
            {
                Directory.CreateDirectory(klasor);

                File.WriteAllLines(aracDosyasi, Araclar.Tumu.Select(a => string.Join(";",
                    a is Kamyonet ? "Kamyonet" : "Otomobil",
                    a.Plaka, a.Marka, a.ModelYili,
                    a.GunlukUcret.ToString(CultureInfo.InvariantCulture),
                    (a as Kamyonet)?.KapasiteKg ?? 0,
                    a.Durum)));

                File.WriteAllLines(kiralamaDosyasi, Servis.Kiralamalar.Tumu.Select(k => string.Join(";",
                    k.Arac.Plaka, k.Musteri.Replace(";", " "), k.Gun, k.Sigorta.Ad,
                    k.Km.BaslangicKm, k.Km.BitisKm, k.IadeEdildi,
                    k.ToplamUcret.ToString(CultureInfo.InvariantCulture))));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler kaydedilemedi: " + ex.Message);
            }
        }

private static void DosyadanYukle()
        {
            try
            {
                var aracSatirlari = File.ReadAllLines(aracDosyasi)
                    .Select(s => s.Split(';')).Where(p => p.Length >= 7);

                foreach (string[] p in aracSatirlari)
                {
                    int yil = int.Parse(p[3]);
                    decimal ucret = decimal.Parse(p[4], CultureInfo.InvariantCulture);

                    Arac arac;
                    if (p[0] == "Kamyonet")
                        arac = new Kamyonet(p[1], p[2], yil, ucret, int.Parse(p[5]));
                    else
                        arac = new Otomobil(p[1], p[2], yil, ucret);

                    arac.Durum = (AracDurumu)Enum.Parse(typeof(AracDurumu), p[6]);
                    Araclar.Ekle(arac);
                }

                if (!File.Exists(kiralamaDosyasi)) return;

                var kiralamaSatirlari = File.ReadAllLines(kiralamaDosyasi)
                    .Select(s => s.Split(';')).Where(p => p.Length >= 7);

                foreach (string[] p in kiralamaSatirlari)
                {
                    Arac arac = Araclar.Tumu.FirstOrDefault(a => a.Plaka == p[0]);
                    if (arac == null) continue;

                    decimal? toplam = null;
                    if (p.Length >= 8)
                        toplam = decimal.Parse(p[7], CultureInfo.InvariantCulture);

                    Kiralama kiralama = new Kiralama(arac, p[1], int.Parse(p[2]), SigortaBul(p[3]),
                        int.Parse(p[4]), toplam);

                    bool iadeEdildi = bool.Parse(p[6]);
                    int bitisKm = int.Parse(p[5]);
                    if (iadeEdildi)
                        kiralama.IadeEt(bitisKm);

                    Servis.Kiralamalar.Ekle(kiralama);
                }

                foreach (Kiralama k in Servis.Kiralamalar.Tumu)
                {
                    if (!k.IadeEdildi && k.Arac.Durum != AracDurumu.Bakimda)
                        k.Arac.Durum = AracDurumu.Kirada;
                }
            }
            catch (Exception ex)
            {
                yuklemeHatasi = true;
                MessageBox.Show("Kayıt dosyası okunamadı: " + ex.Message);
            }
        }



        private static ISigortaPaketi SigortaBul(string ad)
        {
            if (ad == "Geniş Sigorta") return new GenisSigorta();
            if (ad == "Tam Koruma") return new TamKoruma();
            return new TemelSigorta();
        }



        private static void AraclariYukle()
        {
            Araclar.Ekle(new Otomobil("38 ABC 123", "Renault", 2022, 1000m));
            Araclar.Ekle(new Otomobil("38 DEF 456", "Ford", 2021, 1200m));
            Araclar.Ekle(new Otomobil("38 GHI 789", "Fiat", 2020, 900m));
            Araclar.Ekle(new Kamyonet("38 JKL 012", "Ford", 2023, 1800m, 1500));
            Araclar.Ekle(new Otomobil("38 MNO 345", "Renault", 2023, 1100m));
            Araclar.Ekle(new Otomobil("38 PRS 678", "Toyota", 2024, 1400m));
            Araclar.Ekle(new Kamyonet("38 TUV 901", "Fiat", 2019, 1300m, 900));
            Araclar.Ekle(new Kamyonet("38 YZA 234", "Volkswagen", 2022, 2000m, 2000));
        }

        private static void KiralamalariYukle()
        {
            Arac abc = Araclar.Tumu[0];
            Arac def = Araclar.Tumu[1];
            Arac ghi = Araclar.Tumu[2];
            Arac jkl = Araclar.Tumu[3];
            Arac mno = Araclar.Tumu[4];

            Servis.IadeAl(Servis.Kirala(abc, "Ali Yılmaz", 3, new TemelSigorta(), 45000), 45400);
            Servis.IadeAl(Servis.Kirala(abc, "Zeynep Arslan", 4, new GenisSigorta(), 45400), 46000);
            Servis.IadeAl(Servis.Kirala(abc, "Can Öztürk", 1, new TamKoruma(), 46000), 46120);
            Servis.IadeAl(Servis.Kirala(mno, "Elif Şahin", 7, new TemelSigorta(), 12000), 13100);

            Servis.Kirala(def, "Ayşe Demir", 5, new GenisSigorta(), 30000);
            Servis.Kirala(jkl, "Mehmet Kaya", 2, new TamKoruma(), 8000);

            ghi.Durum = AracDurumu.Bakimda;
        }
    }
}