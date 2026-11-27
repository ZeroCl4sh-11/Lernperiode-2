int auswahl = 0;
List<int> einnahmenMonate = new List<int>();
List<string> einnahmenNamen = new List<string>();
List<double> einnahmenBeträge = new List<double>();
List<int> ausgabenMonate = new List<int>();
List<string> ausgabenNamen = new List<string>();
List<double> ausgabenBeträge = new List<double>();
string[] monatsNamen = { "Januar", "Februar", "März", "April", "Mai", "Juni", "Juli", "August", "September", "Oktober", "November", "Dezember" };
string dateiPfad = "daten.txt";

// Gespeicherte Daten beim Start laden
if (File.Exists(dateiPfad))
{
    string[] zeilen = File.ReadAllLines(dateiPfad);

    foreach (string zeile in zeilen)
    {
        string[] teile = zeile.Split(';');

        if (teile.Length == 4 && teile[0] == "E")
        {
            einnahmenMonate.Add(int.Parse(teile[1]));
            einnahmenNamen.Add(teile[2]);
            einnahmenBeträge.Add(double.Parse(teile[3]));
        }

        if (teile.Length == 4 && teile[0] == "A")
        {
            ausgabenMonate.Add(int.Parse(teile[1]));
            ausgabenNamen.Add(teile[2]);
            ausgabenBeträge.Add(double.Parse(teile[3]));
        }
    }

    Console.WriteLine(zeilen.Length + " Einträge geladen.\n");
}

while (auswahl != 5)
{
    Console.WriteLine("================================");
    Console.WriteLine("   MEIN KONTOSTANDRECHNER");
    Console.WriteLine("================================");
    Console.WriteLine("1 - Einnahme eingeben");
    Console.WriteLine("2 - Ausgabe eingeben");
    Console.WriteLine("3 - Kontostand anzeigen");
    Console.WriteLine("4 - Monatsübersicht anzeigen");
    Console.WriteLine("5 - Beenden\n");
    Console.WriteLine("Bitte wähle eine Option:");

    while (!int.TryParse(Console.ReadLine(), out auswahl) || auswahl < 1 || auswahl > 5)
    {
        Console.WriteLine("Ungültig! Bitte gib eine Zahl von 1 bis 5 ein:");
    }

    switch (auswahl)
    {
        case 1:
            Console.WriteLine("Für welchen Monat? (1-12)");
            int monatE;
            while (!int.TryParse(Console.ReadLine(), out monatE) || monatE < 1 || monatE > 12)
            {
                Console.WriteLine("Ungültig! Bitte gib einen Monat von 1 bis 12 ein:");
            }
            einnahmenMonate.Add(monatE);

            Console.WriteLine("Wie heisst deine Einnahme?");
            string nameEinnahme = Console.ReadLine().Replace(";", ",");
            einnahmenNamen.Add(nameEinnahme);

            Console.WriteLine("Wie hoch ist deine Einnahme?");
            double einnahme;
            while (!double.TryParse(Console.ReadLine(), out einnahme) || einnahme < 0)
            {
                Console.WriteLine("Ungültig! Bitte gib einen positiven Betrag ein:");
            }
            einnahmenBeträge.Add(einnahme);

            File.AppendAllText(dateiPfad, "E;" + monatE + ";" + nameEinnahme + ";" + einnahme + Environment.NewLine);

            Console.WriteLine("Gespeichert für " + monatsNamen[monatE - 1] + "!");
            break;

        case 2:
            Console.WriteLine("Für welchen Monat? (1-12)");
            int monatA;
            while (!int.TryParse(Console.ReadLine(), out monatA) || monatA < 1 || monatA > 12)
            {
                Console.WriteLine("Ungültig! Bitte gib einen Monat von 1 bis 12 ein:");
            }
            ausgabenMonate.Add(monatA);

            Console.WriteLine("Wie heisst deine Ausgabe?");
            string nameAusgabe = Console.ReadLine().Replace(";", ",");
            ausgabenNamen.Add(nameAusgabe);

            Console.WriteLine("Wie hoch ist deine Ausgabe?");
            double ausgabe;
            while (!double.TryParse(Console.ReadLine(), out ausgabe) || ausgabe < 0)
            {
                Console.WriteLine("Ungültig! Bitte gib einen positiven Betrag ein:");
            }
            ausgabenBeträge.Add(ausgabe);

            File.AppendAllText(dateiPfad, "A;" + monatA + ";" + nameAusgabe + ";" + ausgabe + Environment.NewLine);

            Console.WriteLine("Gespeichert für " + monatsNamen[monatA - 1] + "!");
            break;

        case 3:
            Console.WriteLine("Kontostand anzeigen");

            double summeEinnahmen = einnahmenBeträge.Sum();
            double summeAusgaben = ausgabenBeträge.Sum();
            double kontostand = summeEinnahmen - summeAusgaben;
            Console.WriteLine(kontostand.ToString("F2") + " CHF");
            break;

        case 4:
            Console.WriteLine("Welchen Monat willst du sehen? (1-12)");
            int gewählterMonat;
            while (!int.TryParse(Console.ReadLine(), out gewählterMonat) || gewählterMonat < 1 || gewählterMonat > 12)
            {
                Console.WriteLine("Ungültig! Bitte gib einen Monat von 1 bis 12 ein:");
            }

            double einnahmenMonat = 0;
            double ausgabenMonat = 0;
            int anzahlEinnahmen = 0;
            int anzahlAusgaben = 0;
            double grössteAusgabe = 0;
            string grössteAusgabeName = "";

            Console.WriteLine("===== MONATSÜBERSICHT: " + monatsNamen[gewählterMonat - 1] + " =====");

            Console.WriteLine("Einnahmen:");
            for (int i = 0; i < einnahmenNamen.Count; i++)
            {
                if (einnahmenMonate[i] == gewählterMonat)
                {
                    Console.WriteLine("  + " + einnahmenNamen[i] + ": " + einnahmenBeträge[i].ToString("F2") + " CHF");
                    einnahmenMonat = einnahmenMonat + einnahmenBeträge[i];
                    anzahlEinnahmen++;
                }
            }
            if (anzahlEinnahmen == 0)
            {
                Console.WriteLine("  (keine Einnahmen in diesem Monat)");
            }

            Console.WriteLine("Ausgaben:");
            for (int i = 0; i < ausgabenNamen.Count; i++)
            {
                if (ausgabenMonate[i] == gewählterMonat)
                {
                    Console.WriteLine("  - " + ausgabenNamen[i] + ": " + ausgabenBeträge[i].ToString("F2") + " CHF");
                    ausgabenMonat = ausgabenMonat + ausgabenBeträge[i];
                    anzahlAusgaben++;

                    if (ausgabenBeträge[i] > grössteAusgabe)
                    {
                        grössteAusgabe = ausgabenBeträge[i];
                        grössteAusgabeName = ausgabenNamen[i];
                    }
                }
            }
            if (anzahlAusgaben == 0)
            {
                Console.WriteLine("  (keine Ausgaben in diesem Monat)");
            }

            double bilanz = einnahmenMonat - ausgabenMonat;

            Console.WriteLine("------------------------------");
            Console.WriteLine("Total Einnahmen: " + einnahmenMonat.ToString("F2") + " CHF");
            Console.WriteLine("Total Ausgaben:  " + ausgabenMonat.ToString("F2") + " CHF");
            Console.WriteLine("Kontostand:      " + bilanz.ToString("F2") + " CHF");

            if (anzahlAusgaben > 0)
            {
                Console.WriteLine("Grösste Ausgabe: " + grössteAusgabeName + " (" + grössteAusgabe.ToString("F2") + " CHF)");
            }

            if (bilanz < 0)
            {
                Console.WriteLine("Achtung: Du hast in diesem Monat mehr ausgegeben als eingenommen!");
            }
            break;

        case 5:
            Console.WriteLine("Programm wird beendet.");
            break;
    }
}