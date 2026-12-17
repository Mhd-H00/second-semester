namespace BibliotekSystem.Models;

public class Ansatt : Bruker
{
    private const int MaksLaan = 10;

    public Ansatt(string navn, string epost)
        : base(navn, epost)
    {
    }

    public override bool KanLaane()
    {
        return UtlaanteMedier.Count < MaksLaan;
    }

    public bool HarUtvidetTilgang => true;
}