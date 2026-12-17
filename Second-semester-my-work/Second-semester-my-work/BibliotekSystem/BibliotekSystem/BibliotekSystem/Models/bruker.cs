namespace BibliotekSystem.Models;

public abstract class Bruker
{
    private static int _brukerCounter = 1;
    private readonly string _brukerID;
    private string _epost;

    public string BrukerID => _brukerID;
    public string Navn { get; set; }

    public string Epost
    {
        get => _epost;
        set
        {
            if (!value.Contains('@'))
                throw new ArgumentException("E-post må inneholde '@'");
            _epost = value;
        }
    }

    public List<Media> UtlaanteMedier { get; set; } = new();

    protected Bruker(string navn, string epost)
    {
        Navn = navn;
        Epost = epost;
        _brukerID = $"B{_brukerCounter:D3}";
        _brukerCounter++;
    }

    public abstract bool KanLaane();
}