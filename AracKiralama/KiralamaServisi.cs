using System;

namespace AracKiralama
{
    public class KiralamaServisi
    {
        public Depo<Kiralama> Kiralamalar { get; } = new Depo<Kiralama>();

        public event Action<Kiralama> AracIadeEdildi;

        public Kiralama Kirala(Arac arac, string musteri, int gun, ISigortaPaketi sigorta, int baslangicKm)
        {
            if (arac == null)
                throw new ArgumentException("Bir araç seçin.");

            if (sigorta == null)
                throw new ArgumentException("Bir sigorta paketi seçin.");

            if (string.IsNullOrWhiteSpace(musteri))
                throw new ArgumentException("Müşteri adı boş olamaz.");

            if (gun <= 0)
                throw new ArgumentException("Gün sayısı 0'dan büyük olmalı.");

            if (baslangicKm < 0)
                throw new ArgumentException("Kilometre negatif olamaz.");

            if (arac.Durum != AracDurumu.Musait)
                throw new AracMusaitDegilException($"{arac.Plaka} plakalı araç müsait değil.");

            Kiralama kiralama = new Kiralama(arac, musteri.Trim(), gun, sigorta, baslangicKm);
            Kiralamalar.Ekle(kiralama);
            arac.Durum = AracDurumu.Kirada;

            return kiralama;
        }

        public void IadeAl(Kiralama kiralama, int bitisKm)
        {
            if (kiralama == null)
                throw new ArgumentException("Bir kiralama seçin.");

            if (kiralama.IadeEdildi)
                throw new ArgumentException("Bu kiralama zaten iade edilmiş.");

            if (bitisKm < kiralama.Km.BaslangicKm)
                throw new ArgumentException("Bitiş km, başlangıç km'den küçük olamaz.");

            kiralama.IadeEt(bitisKm);
            kiralama.Arac.Durum = AracDurumu.Musait;

            AracIadeEdildi?.Invoke(kiralama);
        }

        public void BakimaAl(Arac arac)
        {
            if (arac == null)
                throw new ArgumentException("Bir araç seçin.");

            if (arac.Durum == AracDurumu.Kirada)
                throw new AracMusaitDegilException($"{arac.Plaka} plakalı araç kirada, bakıma alınamaz.");

            if (arac.Durum == AracDurumu.Bakimda)
                throw new ArgumentException("Araç zaten bakımda.");

            arac.Durum = AracDurumu.Bakimda;
        }

        public void BakimdanCikar(Arac arac)
        {
            if (arac == null)
                throw new ArgumentException("Bir araç seçin.");

            if (arac.Durum != AracDurumu.Bakimda)
                throw new ArgumentException("Araç bakımda değil.");

            arac.Durum = AracDurumu.Musait;
        }
    }
}