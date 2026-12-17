﻿using BibliotekSystem.Models;
using BibliotekSystem.Services;

namespace BibliotekSystem;

class Program
{
    static Bibliotek bibliotek = new();

    static void Main(string[] args)
    {
        // 👥 Noen testbrukere og medier for å komme i gang
        var ansatt = new Ansatt("Admin Bruker", "admin@bibliotek.no");
        var medlem = new Medlem("Kari Nordmann", "kari@epost.no");
        bibliotek.RegistrerBruker(ansatt);
        bibliotek.RegistrerBruker(medlem);

        bibliotek.LeggTilMedia(new Bok("1984", 1949, "George Orwell", 328), ansatt);
        bibliotek.LeggTilMedia(new Lydbok("Sapiens", 2011, "Yuval Harari", new TimeSpan(15, 17, 0)), ansatt);
        bibliotek.LeggTilMedia(new Ebok("Clean Code", 2008, "Robert Martin", 2.8), ansatt);
        bibliotek.LeggTilMedia(new Tidsskrift("National Geographic", 2026, 3, "Mars"), ansatt);

        while (true)
        {
            Console.WriteLine("\n=== Biblioteksystem ===");
            Console.WriteLine("1. Vis tilgjengelige medier");
            Console.WriteLine("2. Lån medie");
            Console.WriteLine("3. Lever inn medie");
            Console.WriteLine("4. Vis mine utlån");
            Console.WriteLine("5. Legg til nytt medie (kun ansatte)");
            Console.WriteLine("6. Registrer ny bruker");
            Console.WriteLine("0. Avslutt");
            Console.Write("Velg alternativ: ");
            string valg = Console.ReadLine();

            switch (valg)
            {
                case "1":
                    bibliotek.VisTilgjengeligeMedier();
                    break;
                case "2":
                    Console.Write("Skriv inn BrukerID: ");
                    string brukerIdLaan = Console.ReadLine();
                    Console.Write("Skriv inn MediaID: ");
                    string mediaIdLaan = Console.ReadLine();
                    bibliotek.LaanMedia(mediaIdLaan, brukerIdLaan);
                    break;
                case "3":
                    Console.Write("Skriv inn BrukerID: ");
                    string brukerIdLever = Console.ReadLine();
                    Console.Write("Skriv inn MediaID: ");
                    string mediaIdLever = Console.ReadLine();
                    bibliotek.LeverInnMedia(mediaIdLever, brukerIdLever);
                    break;
                case "4":
                    Console.Write("Skriv inn BrukerID: ");
                    string brukerIdUtlaan = Console.ReadLine();
                    bibliotek.VisMineUtlaan(brukerIdUtlaan);
                    break;
                case "5":
                    Console.Write("Skriv inn BrukerID (må være ansatt): ");
                    string ansattId = Console.ReadLine();
                    var bruker = bibliotek.BrukerRegister.FirstOrDefault(b => b.BrukerID == ansattId && b is Ansatt);
                    if (bruker is not Ansatt ansattBruker)
                    {
                        Console.WriteLine("❌ Ikke gyldig ansatt.");
                        break;
                    }

                    Console.WriteLine("Velg medietype: 1=Bok, 2=Lydbok, 3=Ebok, 4=Tidsskrift");
                    string type = Console.ReadLine();

                    Console.Write("Tittel: ");
                    string tittel = Console.ReadLine();
                    Console.Write("Publiseringsår: ");
                    int publiseringsaar = int.Parse(Console.ReadLine());

                    switch (type)
                    {
                        case "1":
                            Console.Write("Forfatter: ");
                            string forfatter = Console.ReadLine();
                            Console.Write("Antall sider: ");
                            int sider = int.Parse(Console.ReadLine());
                            bibliotek.LeggTilMedia(new Bok(tittel, publiseringsaar, forfatter, sider), ansattBruker);
                            break;
                        case "2":
                            Console.Write("Forfatter: ");
                            string lydbokForfatter = Console.ReadLine();
                            Console.Write("Varighet (timer): ");
                            int timer = int.Parse(Console.ReadLine());
                            Console.Write("Varighet (minutter): ");
                            int minutter = int.Parse(Console.ReadLine());
                            bibliotek.LeggTilMedia(new Lydbok(tittel, publiseringsaar, lydbokForfatter, new TimeSpan(timer, minutter, 0)), ansattBruker);
                            break;
                        case "3":
                            Console.Write("Forfatter: ");
                            string eforfatter = Console.ReadLine();
                            Console.Write("Filstørrelse (MB): ");
                            double størrelse = double.Parse(Console.ReadLine());
                            bibliotek.LeggTilMedia(new Ebok(tittel, publiseringsaar, eforfatter, størrelse), ansattBruker);
                            break;
                        case "4":
                            Console.Write("Utgave: ");
                            int utgave = int.Parse(Console.ReadLine());
                            Console.Write("Måned: ");
                            string maaned = Console.ReadLine();
                            bibliotek.LeggTilMedia(new Tidsskrift(tittel, publiseringsaar, utgave, maaned), ansattBruker);
                            break;
                        default:
                            Console.WriteLine("❌ Ugyldig medietype.");
                            break;
                    }

                    break;
                case "6":
                    Console.Write("Navn: ");
                    string navn = Console.ReadLine();
                    Console.Write("E-post: ");
                    string epost = Console.ReadLine();
                    Console.Write("Er du ansatt? (j/n): ");
                    string rolle = Console.ReadLine();

                    if (rolle.ToLower() == "j")
                        bibliotek.RegistrerBruker(new Ansatt(navn, epost));
                    else
                        bibliotek.RegistrerBruker(new Medlem(navn, epost));
                    break;
                case "0":
                    Console.WriteLine("Avslutter...");
                    return;
                default:
                    Console.WriteLine("Ugyldig valg. Prøv igjen.");
                    break;
            }
        }
    }
}
