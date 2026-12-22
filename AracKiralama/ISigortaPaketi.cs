

namespace AracKiralama
{
    public interface ISigortaPaketi
    {
        string Ad { get; }          
        decimal Ucret(int gun);   
    }
}