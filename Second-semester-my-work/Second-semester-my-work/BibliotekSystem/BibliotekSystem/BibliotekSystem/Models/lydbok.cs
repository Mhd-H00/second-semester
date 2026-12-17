namespace BibliotekSystem.Models;

public class Lydbok : Media
{
    public string Forfatter { get; set; }
    public TimeSpan Varighet { get; set; }

    public Lydbok(string tittel, int publiseringsaar, string forfatter, TimeSpan varighet)
        : base(tittel, publiseringsaar)
    {
        Forfatter = forfatter;
        Varighet = varighet;
        LaanePeriodeDager = 7;
    }

    public override void VisInfo()
    {
        Console.WriteLine($"[{MediaID}] Lydbok: '{Tittel}' av {Forfatter} - {Varighet}");
    }
}