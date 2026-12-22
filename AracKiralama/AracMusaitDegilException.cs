using System;

namespace AracKiralama
{
    public class AracMusaitDegilException : Exception
    {
        public AracMusaitDegilException(string mesaj) : base(mesaj)
        {
        }
    }
}
