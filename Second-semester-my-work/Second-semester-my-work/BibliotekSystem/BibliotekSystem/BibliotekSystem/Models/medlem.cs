namespace BibliotekSystem.Models;

public class Medlem : Bruker
{
    private const int MaksLaan = 5;

    public Medlem(string navn, string epost)
        : base(navn, epost)
    {
    }

    public override bool KanLaane()
    {
        return UtlaanteMedier.Count < MaksLaan;
    }
}