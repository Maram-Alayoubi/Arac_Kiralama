namespace AracKiralama
{
    public class Kiralama
    {
        public Arac Arac { get; }
        public string Musteri { get; }
        public int Gun { get; }
        public ISigortaPaketi Sigorta { get; }
        public decimal ToplamUcret { get; }
        public KmBilgisi Km { get; private set; }
        public bool IadeEdildi { get; private set; }

        public Kiralama(Arac arac, string musteri, int gun, ISigortaPaketi sigorta, int baslangicKm, decimal? toplamUcret = null)
        {
            Arac = arac;
            Musteri = musteri;
            Gun = gun;
            Sigorta = sigorta;
            ToplamUcret = toplamUcret ?? (arac.KiralamaUcreti(gun) + sigorta.Ucret(gun));
            Km = new KmBilgisi(baslangicKm, baslangicKm);
        }

        public void IadeEt(int bitisKm)
        {
            Km = new KmBilgisi(Km.BaslangicKm, bitisKm);
            IadeEdildi = true;
        }

        public override string ToString()
        {
            string metin = $"{Arac.Plaka} · {Musteri} · {Gun} gün · {ToplamUcret:N2} TL";

            if (IadeEdildi)
                metin += " · İade edildi";

            return metin;
        }
    }
}