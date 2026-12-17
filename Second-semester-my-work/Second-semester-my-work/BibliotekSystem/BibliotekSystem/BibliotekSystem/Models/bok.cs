namespace BibliotekSystem.Models;

public class Bok : Media
{
    public string Forfatter { get; set; }
    public int AntallSider { get; set; }

    public Bok(string tittel, int publiseringsaar, string forfatter, int antallSider)
        : base(tittel, publiseringsaar)
    {
        Forfatter = forfatter;
        AntallSider = antallSider;
        LaanePeriodeDager = 14;
    }

    public override void VisInfo()
    {
        Console.WriteLine($"[{MediaID}] Bok: '{Tittel}' av {Forfatter} ({Publiseringsaar}) - {AntallSider} sider");
    }
}