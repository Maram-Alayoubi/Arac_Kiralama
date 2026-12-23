// Maram Alayoubi (modul 2)


using System;

namespace AracKiralama
{
    public struct KmBilgisi
    {
        public int BaslangicKm { get; }  
        public int BitisKm { get; }  

        public KmBilgisi(int baslangicKm, int bitisKm)
        {
            BaslangicKm = baslangicKm;
            BitisKm = bitisKm;
        }
    }
}