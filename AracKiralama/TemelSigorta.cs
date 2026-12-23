// Maram Alayoubi (modul 2)


namespace AracKiralama
{
    public class TemelSigorta : ISigortaPaketi
    {
        public string Ad  {    get { return "Temel Sigorta"; }   }
        public decimal Ucret(int gun)
        {
            return gun * 100m;  
        }

        public override string ToString()
        {
            return Ad;
        }
    }
}