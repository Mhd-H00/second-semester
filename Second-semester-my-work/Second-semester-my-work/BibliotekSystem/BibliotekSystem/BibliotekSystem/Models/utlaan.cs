namespace BibliotekSystem.Models;

public class Utlaan
{
    private static int _counter = 1;
    public string UtlaansID { get; }
    public Media Media { get; set; }
    public Bruker Bruker { get; set; }
    public DateTime UtlaansDato { get; set; }
    public DateTime ForventetInnleveringsDato { get; set; }
    public DateTime? InnlevertDato { get; set; }

    public Utlaan(Media media, Bruker bruker)
    {
        UtlaansID = $"U{_counter:D3}";
        _counter++;
        Media = media;
        Bruker = bruker;
        UtlaansDato = DateTime.Now;
        ForventetInnleveringsDato = UtlaansDato.AddDays(media.LaanePeriodeDager);
    }

    public bool ErForsinket()
    {
        return !InnlevertDato.HasValue && DateTime.Now > ForventetInnleveringsDato;
    }
}