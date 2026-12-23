// Maram Alayoubi (modul 2)

namespace AracKiralama
{
    public class TamKoruma : ISigortaPaketi
    {
        public string Ad { get { return "Tam Koruma"; } }

        public decimal Ucret(int gun)
        {
            return gun * 350m;   
        }

        public override string ToString()
        {
            return Ad;
        }
    }
}