namespace BibliotekSystem.Models;

public abstract class Media
{
    private static int _mediaCounter = 1;
    private readonly string _mediaID;
    private bool _erUtlaant;

    public string Tittel { get; set; }
    public string MediaID => _mediaID;
    public int Publiseringsaar { get; set; }

    public bool ErUtlaant
    {
        get => _erUtlaant;
        set => _erUtlaant = value;
    }

    public int LaanePeriodeDager { get; protected set; }

    protected Media(string tittel, int publiseringsaar)
    {
        if (publiseringsaar < 1800 || publiseringsaar > 2026)
            throw new ArgumentException("Publiseringsår må være mellom 1800 og 2026.");

        Tittel = tittel;
        Publiseringsaar = publiseringsaar;
        _mediaID = $"M{_mediaCounter:D3}";
        _mediaCounter++;
        _erUtlaant = false;
    }

    public abstract void VisInfo();
}