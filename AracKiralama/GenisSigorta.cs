// Maram Alayoubi (modul 2)

namespace AracKiralama
{
    public class GenisSigorta : ISigortaPaketi
    {
        public string Ad { get { return "Geniş Sigorta"; } }

        public decimal Ucret(int gun)
        {
            return gun * 200m;   
        }

        public override string ToString()
        {
            return Ad;
        }
    }
}