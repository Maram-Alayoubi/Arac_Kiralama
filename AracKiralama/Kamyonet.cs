// Emine Elbekkur ( Modul 1)


using System;

namespace AracKiralama
{
    public class Kamyonet : Arac
    {
        private int kapasiteKg;

        public int KapasiteKg
        {
            get { return kapasiteKg; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Kapasite 0'dan büyük olmalı.");
                kapasiteKg = value;
            }
        }

        public Kamyonet(string plaka, string marka)
            : base(plaka, marka)
        {
            KapasiteKg = 1000;
        }

        public Kamyonet(string plaka, string marka, int modelYili, decimal gunlukUcret, int kapasiteKg)
            : base(plaka, marka, modelYili, gunlukUcret)
        {
            KapasiteKg = kapasiteKg;
        }

        public override decimal KiralamaUcreti(int gun)
        {
            decimal ucret = gun * GunlukUcret;

            if (KapasiteKg > 1000)
                ucret += gun * 200m;

            return ucret;
        }

        public override string ToString()
        {
            return base.ToString() + $" · Kamyonet ({KapasiteKg} kg)";
        }
    }
}