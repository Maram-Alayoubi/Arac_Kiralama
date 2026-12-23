// Yazan: Israa ALMATAR - Modül 3

using System;
using System.Collections.Generic;
using System.Linq;

namespace AracKiralama
{
    public class Depo<T> where T : class
    {
        private readonly List<T> _ogeler = new List<T>();

        public int Sayi => _ogeler.Count;

        public IReadOnlyList<T> Tumu => _ogeler;

        public void Ekle(T oge)
        {
            if (oge == null)
                throw new ArgumentNullException(nameof(oge));

            _ogeler.Add(oge);
        }

        public bool Sil(T oge)
        {
            if (oge == null)
                return false;

            return _ogeler.Remove(oge);
        }

        public List<T> Listele()
        {
            return new List<T>(_ogeler);
        }

        public List<T> Filtrele(Func<T, bool> kosul)
        {
            if (kosul == null)
                throw new ArgumentNullException(nameof(kosul));

            return _ogeler.Where(kosul).ToList();
        }
    }
}