// Emine Elbekkur ( Modul 1)


namespace AracKiralama
{
    public class Otomobil : Arac
    {
        public Otomobil(string plaka, string marka)
            : base(plaka, marka)
        {
        }

        public Otomobil(string plaka, string marka, int modelYili, decimal gunlukUcret)
            : base(plaka, marka, modelYili, gunlukUcret)
        {
        }

        public override decimal KiralamaUcreti(int gun)
        {
            return gun * GunlukUcret;
        }

        public override string ToString()
        {
            return base.ToString() + "   · Otomobil";
        }
    }
}