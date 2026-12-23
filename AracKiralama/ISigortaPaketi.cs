// Maram Alayoubi (modul 2)

namespace AracKiralama
{
    public interface ISigortaPaketi
    {
        string Ad { get; }          
        decimal Ucret(int gun);   
    }
}