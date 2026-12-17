namespace BibliotekSystem.Models;

public class Tidsskrift : Media
{
    public int UtgaveNummer { get; set; }
    public string Maaned { get; set; }

    public Tidsskrift(string tittel, int publiseringsaar, int utgaveNummer, string maaned)
        : base(tittel, publiseringsaar)
    {
        UtgaveNummer = utgaveNummer;
        Maaned = maaned;
        LaanePeriodeDager = 3;
    }

    public override void VisInfo()
    {
        Console.WriteLine($"[{MediaID}] Tidsskrift: '{Tittel}' - Utgave {UtgaveNummer}, {Maaned} {Publiseringsaar}");
    }
}