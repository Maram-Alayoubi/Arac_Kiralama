// Emine Elbekkur ( Modul 1)

using System;

namespace AracKiralama
{
    public abstract class Arac : IComparable<Arac>
    {
        private static int sayac = 0;

        private string plaka;
        private string marka;
        private int modelYili;
        private decimal gunlukUcret;

        public int Id { get; private set; }
        public AracDurumu Durum { get; set; }

        public string Plaka
        {
            get { return plaka; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Plaka boş olamaz.");
                plaka = value.Trim().ToUpperInvariant();
            }
        }

        public string Marka
        {
            get { return marka; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Marka boş olamaz.");
                marka = value.Trim();
            }
        }

        public int ModelYili
        {
            get { return modelYili; }
            set
            {
                if (value < 1990 || value > DateTime.Now.Year + 1)
                    throw new ArgumentException("Model yılı 1990 ile gelecek yıl arasında olmalı.");
                modelYili = value;
            }
        }

        public decimal GunlukUcret
        {
            get { return gunlukUcret; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Günlük ücret 0'dan büyük olmalı.");
                gunlukUcret = value;
            }
        }

        protected Arac(string plaka, string marka)
            : this(plaka, marka, DateTime.Now.Year, 1000m)
        {
        }

        protected Arac(string plaka, string marka, int modelYili, decimal gunlukUcret)
        {
            Plaka = plaka;
            Marka = marka;
            ModelYili = modelYili;
            GunlukUcret = gunlukUcret;
            Durum = AracDurumu.Musait;

            // Doğrulamalardan sonra Id verilir
            sayac++;
            Id = sayac;
        }

        public abstract decimal KiralamaUcreti(int gun);

        public int CompareTo(Arac diger)
        {
            if (diger == null) return 1;
            return GunlukUcret.CompareTo(diger.GunlukUcret);
        }

        public override string ToString()
        {
            string durumMetni = "Müsait";

            if (Durum == AracDurumu.Kirada) durumMetni = "Kirada";
            else if (Durum == AracDurumu.Bakimda) durumMetni = "Bakımda";

            return $"{Plaka} · {Marka} · {durumMetni}";
        }
    }
}