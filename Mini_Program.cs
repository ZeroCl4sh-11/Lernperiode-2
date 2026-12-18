Console.WriteLine("------------------------------------------");
Console.WriteLine("Willkommen zu meinem Hausaufgaben - Planer");
Console.WriteLine("------------------------------------------");
Console.WriteLine("Wie heisst du?");
string name = Console.ReadLine();
Console.WriteLine("Hallo " + name);
Console.WriteLine(" Welches Fach willst du lernen?");

List<string> wochentage = new List<string> { "Montag", "Dienstag", "Mittwoch", "Donnerstag", "Freitag", "Samstag", "Sonntag" };
string[] fächer = { "Mathe", "Deutsch", "Französisch", "Englisch", "FRW", "TEU", "Wirtschaft", "Informatik", "Sport" };
List<string> einträge = new List<string>();
int gesamtMinuten = 0;

while (true)
{
    Console.WriteLine();
    for (int i = 0; i < fächer.Length; i++)
    {
        Console.WriteLine((i + 1) + ") " + fächer[i]);
    }
    Console.WriteLine("0) Fertig");
    Console.WriteLine("Gib die Nummer des Faches ein (0 = fertig)");

    int nummer;
    if (!int.TryParse(Console.ReadLine(), out nummer) || nummer < 0 || nummer > fächer.Length)
    {
        Console.WriteLine("Diese Nummer gibt es nicht.");
        continue;
    }

    if (nummer == 0)
    {
        break;
    }

    string fach = fächer[nummer - 1];

    Console.WriteLine("Wie lautet der konkrete Auftrag?");
    string auftrag = Console.ReadLine();

    string abgabetag;
    while (true)
    {
        Console.WriteLine("Wann musst du fertig sein? (Wochentag)");
        abgabetag = Console.ReadLine();
        if (wochentage.Contains(abgabetag))
        {
            break;
        }
        Console.WriteLine("Probiere nochmal den Wochentag einzugeben");
    }

    string arbeitstag;
    while (true)
    {
        Console.WriteLine("An welchem Tag hast du Zeit, den Auftrag zu machen?");
        arbeitstag = Console.ReadLine();
        if (wochentage.Contains(arbeitstag))
        {
            break;
        }
        Console.WriteLine("Probiere nochmal den Wochentag einzugeben");
    }

    Console.WriteLine("Um wie viel Uhr? (z. B. 16:00)");
    string uhrzeit = Console.ReadLine();

    int minuten;
    while (true)
    {
        Console.WriteLine("Wie viele Minuten brauchst du dafür?");
        if (int.TryParse(Console.ReadLine(), out minuten))
        {
            break;
        }
        Console.WriteLine("Bitte gib eine Zahl ein.");
    }
    gesamtMinuten = gesamtMinuten + minuten;

    string wichtigkeit;
    while (true)
    {
        Console.WriteLine("Ist der Auftrag wichtig oder normal?");
        wichtigkeit = Console.ReadLine();
        if (wichtigkeit == "wichtig" || wichtigkeit == "normal")
        {
            break;
        }
        Console.WriteLine("Bitte schreibe wichtig oder normal.");
    }

    einträge.Add(fach + ": " + auftrag + " | Abgabe: " + abgabetag + " | Machen am " + arbeitstag + " um " + uhrzeit
        + " | " + minuten + " Minuten | " + wichtigkeit);
    Console.WriteLine("Eingetragen!");
}

Console.WriteLine("------------------------------------------");
Console.WriteLine("Deine Hausaufgaben:");
int zähler = 1;
foreach (string eintrag in einträge)
{
    Console.WriteLine(zähler + ") " + eintrag);
    zähler = zähler + 1;
}
Console.WriteLine("------------------------------------------");
Console.WriteLine("Anzahl Hausaufgaben: " + einträge.Count);
Console.WriteLine("Gesamtzeit: " + gesamtMinuten + " Minuten");
Console.WriteLine("------------------------------------------");