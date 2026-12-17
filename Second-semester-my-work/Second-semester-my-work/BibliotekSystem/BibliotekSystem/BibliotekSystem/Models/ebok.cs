namespace BibliotekSystem.Models;

public class Ebok : Media
{
    public string Forfatter { get; set; }
    public double FilStorrelseMB { get; set; }

    public Ebok(string tittel, int publiseringsaar, string forfatter, double filstorrelseMB)
        : base(tittel, publiseringsaar)
    {
        Forfatter = forfatter;
        FilStorrelseMB = filstorrelseMB;
        LaanePeriodeDager = 21;
    }

    public override void VisInfo()
    {
        Console.WriteLine($"[{MediaID}] E-bok: '{Tittel}' av {Forfatter} - {FilStorrelseMB} MB");
    }
}