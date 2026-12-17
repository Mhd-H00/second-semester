using BibliotekSystem.Models;

namespace BibliotekSystem.Services;

public class Bibliotek
{
    public List<Media> MedieRegister { get; private set; } = new();
    public List<Bruker> BrukerRegister { get; private set; } = new();
    public List<Utlaan> UtlaansHistorikk { get; private set; } = new();

    public void RegistrerBruker(Bruker bruker)
    {
        BrukerRegister.Add(bruker);
        Console.WriteLine($"✅ Bruker '{bruker.Navn}' ble registrert med ID: {bruker.BrukerID}");
    }

    public void LeggTilMedia(Media media, Bruker bruker)
    {
        if (bruker is Ansatt)
        {
            MedieRegister.Add(media);
            Console.WriteLine($"✅ Media '{media.Tittel}' lagt til av ansatt {bruker.Navn}");
        }
        else
        {
            Console.WriteLine("❌ Kun ansatte kan legge til nye medier.");
        }
    }

    public void VisTilgjengeligeMedier()
    {
        Console.WriteLine("\n=== Tilgjengelige medier ===");
        foreach (var media in MedieRegister.Where(m => !m.ErUtlaant))
        {
            media.VisInfo();
        }
    }

    public void LaanMedia(string mediaID, string brukerID)
    {
        var media = MedieRegister.FirstOrDefault(m => m.MediaID == mediaID);
        var bruker = BrukerRegister.FirstOrDefault(b => b.BrukerID == brukerID);

        if (media == null || bruker == null)
        {
            Console.WriteLine("❌ Ugyldig MediaID eller BrukerID.");
            return;
        }

        if (media.ErUtlaant)
        {
            Console.WriteLine("❌ Dette mediet er allerede utlånt.");
            return;
        }

        if (!bruker.KanLaane())
        {
            Console.WriteLine("❌ Brukeren har nådd maksgrensen for utlån.");
            return;
        }

        media.ErUtlaant = true;
        bruker.UtlaanteMedier.Add(media);

        var utlaan = new Utlaan(media, bruker);
        UtlaansHistorikk.Add(utlaan);

        Console.WriteLine($"✅ '{media.Tittel}' ble lånt til {bruker.Navn}");
        Console.WriteLine($"📅 Forventet innlevering: {utlaan.ForventetInnleveringsDato:dd.MM.yyyy}");
    }

    public void LeverInnMedia(string mediaID, string brukerID)
    {
        var media = MedieRegister.FirstOrDefault(m => m.MediaID == mediaID);
        var bruker = BrukerRegister.FirstOrDefault(b => b.BrukerID == brukerID);

        if (media == null || bruker == null)
        {
            Console.WriteLine("❌ Ugyldig MediaID eller BrukerID.");
            return;
        }

        var utlaan = UtlaansHistorikk.FirstOrDefault(u => u.Media == media && u.Bruker == bruker && !u.InnlevertDato.HasValue);

        if (utlaan == null)
        {
            Console.WriteLine("❌ Fant ikke aktivt utlån for dette mediet og brukeren.");
            return;
        }

        utlaan.InnlevertDato = DateTime.Now;
        media.ErUtlaant = false;
        bruker.UtlaanteMedier.Remove(media);

        Console.WriteLine($"✅ '{media.Tittel}' ble levert inn av {bruker.Navn}");
    }

    public void VisMineUtlaan(string brukerID)
    {
        var bruker = BrukerRegister.FirstOrDefault(b => b.BrukerID == brukerID);
        if (bruker == null)
        {
            Console.WriteLine("❌ Ugyldig BrukerID.");
            return;
        }

        Console.WriteLine($"\n=== Aktive utlån for {bruker.Navn} ===");
        foreach (var utlaan in UtlaansHistorikk.Where(u => u.Bruker == bruker && !u.InnlevertDato.HasValue))
        {
            int dagerIgjen = (utlaan.ForventetInnleveringsDato - DateTime.Now).Days;
            Console.WriteLine($"[{utlaan.Media.MediaID}] '{utlaan.Media.Tittel}' - Forfaller: {utlaan.ForventetInnleveringsDato:dd.MM.yyyy} ({dagerIgjen} dager igjen)");
        }
    }
}
