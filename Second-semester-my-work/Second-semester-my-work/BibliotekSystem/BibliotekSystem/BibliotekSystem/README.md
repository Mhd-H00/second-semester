# **Arbeidskrav 1 – Biblioteksystem (C#)**

**Prosjektbeskrivelse**

Dette prosjektet er en konsollbasert implementasjon av et bibliotekssystem utviklet i C#.  
Systemet er laget i henhold til kravene i arbeidskravet og demonstrerer bruk av:

1. Abstrakte klasser
2. Arv
3. Polymorfisme
4. Innkapsling
5. Listebasert lagring (List<T>)
6. Unike ID-er (autogenerert)
7. Feilhåndtering med try-catch
8. Input-validering
9. Menybasert konsollgrensesnitt

All data lagres i minnet under kjøring. Ingen database eller GUI er brukt.


# ️ Prosjektstruktur

Prosjektet er bygget med tydelig objektorientert struktur og delt opp i logiske klasser som reflekterer et virkelig bibliotekssystem.

## Media (abstrakt baseklasse)

Felles grunnklasse for alle medietyper.  
Inneholder autogenerert MediaID, tittel, publiseringsår, utlånsstatus og låneperiode.  
Definerer den abstrakte metoden VisInfo() som implementeres i underklassene.

##  Medietyper

Følgende klasser arver fra Media og implementerer polymorfisk visning:

- Bok– 14 dagers låneperiode
- Lydbok – 7 dagers låneperiode
- EBok – 21 dagers låneperiode
- Tidsskrift – 3 dagers låneperiode

Hver klasse inneholder sine egne spesifikke egenskaper.

##  Bruker (abstrakt baseklasse)

Representerer en generell bruker i systemet.  
Har autogenerert BrukerID, navn, e-post og en liste over aktive utlån.  
Definerer den abstrakte metoden KanLaane().

## Brukertyper

- Medlem – Maks 5 aktive lån
- Ansatt – Maks 10 aktive lån og rettighet til å registrere nye medier

##  Utlån

Representerer en utlånstransaksjon mellom bruker og medie.  
Beregner automatisk forfallsdato basert på mediets låneperiode.  
Inneholder metode for å sjekke om utlånet er forsinket.

## Bibliotek

Systemets hovedklasse som administrerer:

- Register over medier
- Register over brukere
- Historikk over utlån

Inneholder all kjernefunksjonalitet for registrering, utlån, innlevering og visning.  
Implementerer feilhåndtering og tilgangskontroll.


## Menysystem

Programmet bruker en konsollbasert meny:

1. Vis tilgjengelige medier
2. Lån medie
3. Lever inn medie
4. Vis mine utlån
5. Legg til nytt medie
6. Registrer ny bruker
0. Avslutt

Input valideres med int.TryParse.


Validering og Sikkerhet

Implementert validering:

- Tittel kan ikke være tom
- Navn kan ikke være tom
- E-post må inneholde '@'
- Publiseringsår må være mellom 1800–2026
- Unike ID-er genereres automatisk
- Medier kan ikke lånes hvis allerede utlånt
- Bruker kan ikke overskride maksgrense
- Kun ansatte kan legge til nye medier

## Testing

Systemet ble testet ved:

- Opprettelse av testbrukere
- Opprettelse av testmedier
- Testing av:
    - Utlån
    - Innlevering
    - Maksgrense
    - Forsinket utlån
    - Ugyldige ID-er
    - Feilmeldinger

Alle funksjoner ble manuelt testet i konsoll.

## Utfordringer under utvikling

Under utviklingen oppstod følgende utfordringer:

1. Strukturering av abstrakte klasser
2. Riktig bruk av arv og polymorfisme
3. Beregning av forfallsdato
4. Tilgangskontroll (kun ansatte kan legge til medier)
5. Håndtering av ugyldige ID-er
6. Strukturering av meny og input-validering
7. Organisering av prosjektmapper

Disse ble løst ved å:
- Dele klasser i separate filer
- Bruke private settere for innkapsling
- Bruke LINQ (FirstOrDefault)
- Implementere try-catch
- Strukturere prosjektet tydelig

## Ekstra koding-prompts brukt under utviklingen

Under er mer konkrete og oppgavespesifikke prompts som ble brukt for å løse deler av bibliotekssystemet.

* Hvordan lage en statisk teller i C# som genererer unike MediaID-er som M001, M002?
* Hvordan sikre at MediaID genereres automatisk i constructor?
* Hvordan hindre at ErUtlaant kan endres direkte uten metode?
* Hvordan lage en abstrakt baseklasse som tvinger underklasser til å implementere VisInfo()?
* Hvordan beregne forfallsdato basert på LaanePeriodeDager i C#?
* Hvordan bruke DateTime.Today i en klasse?
* Hvordan sjekke om dagens dato er etter forfallsdato?
* Hvordan vise antall dager igjen før innlevering?"
* Hvordan implementere maks 5 lån for Medlem og maks 10 for Ansatt?
* Hvordan bruke Count på List<Media> for å sjekke antall aktive lån?
* Hvordan forhindre utlån dersom bruker har nådd maksgrense?
* Hvordan sjekke at kun Ansatt kan legge til nye medier?
* Hvordan bruke 'is Ansatt' i C#?
* Hvordan kaste exception dersom feil bruker prøver å legge til medie?
* Hvordan finne et objekt i liste basert på ID?
* Hvordan bruke FirstOrDefault og håndtere null?
* Hvordan markere et medie som utlånt og oppdatere liste samtidig?
* Hvordan registrere innleveringsdato i Utlaan-klassen?
* Hvordan lage en robust konsollmeny som ikke krasjer ved feil input?
* Hvordan bruke while(true) og break riktig?
* Hvordan lage en metode som henter gyldig menyvalg?
* Hvordan vise feilmelding uten at programmet stopper?
* Hvordan validere at e-post inneholder '@'?
* Hvordan bruke string.IsNullOrWhiteSpace?
* Hvordan kaste ArgumentException med forklarende melding?
* Hvordan sikre at publiseringsår er innenfor gyldig intervall?


# Refleksjon over egen læring

Gjennom bruk av AI fikk jeg bedre forståelse for:

- Hvordan abstrakte klasser fungerer i praksis
- Hvordan arv og polymorfisme brukes i et realistisk system
- Hvordan håndtere dato- og utlånslogikk
- Hvordan strukturere et større objektorientert prosjekt
- Hvordan skrive mer robust og strukturert kode

AI ble brukt som veiledning, men all kode ble selv implementert, forstått og testet før innlevering.


# Avslutning

Gjennom dette arbeidskravet har jeg fått praktisk erfaring med å utvikle et strukturert bibliotekssystem i C# ved bruk av objektorienterte prinsipper. Oppgaven har hjulpet meg med å forstå hvordan abstrakte klasser, arv og polymorfisme fungerer i et konkret system, og hvordan man kan bruke disse konseptene til å bygge fleksibel og oversiktlig kode.

Jeg har også fått erfaring med å håndtere lister, validere input, generere unike ID-er og implementere enkel tilgangskontroll mellom ulike brukertyper. Arbeidet med menylogikk og feilhåndtering har gitt meg bedre forståelse for hvordan man gjør et konsollprogram mer robust og brukervennlig.

Underveis oppstod det utfordringer knyttet til strukturering av klasser og riktig håndtering av utlånslogikk, men disse ble løst gjennom testing og justering av koden.

Oppgaven har gitt meg en bedre helhetsforståelse av hvordan man planlegger, strukturerer og implementerer et mindre system i C#, og hvordan objektorienterte prinsipper brukes i praksis.
