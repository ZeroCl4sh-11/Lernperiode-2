using System.Runtime.Intrinsics.X86;

Console.WriteLine("------------------------------------------");
Console.WriteLine("Willkommen zu meinem Hausaufgaben - Planer");
Console.WriteLine("------------------------------------------");

string hausaufgaben = "";

while (true)
{
    Console.WriteLine("Für welchen Tag der Woche willst du zuerst planen?");
    Console.WriteLine("Schreibe den Wochentag richtig");
    hausaufgaben = Console.ReadLine();

    if (hausaufgaben == "Montag")
    {
        Console.WriteLine("Welche Fächer hast du Hausaufgaben?");
        break;
    }
    else if (hausaufgaben == "Dienstag")
    {
        Console.WriteLine("Welche Fächer hast du Hausaufgaben");
        break;
    }
    else if (hausaufgaben == "Mittwoch")
    {
        Console.WriteLine("Welche Fächer hast du Hausaufgaben?");
        break;
    }
    else if (hausaufgaben == "Donnerstag")
    {
        Console.WriteLine("Welche Fächer hast du Hausaufgaben?");
        break;
    }
    else if (hausaufgaben == "Freitag")
    {
        Console.WriteLine("Welche Fächer hast du Hausaufgaben?");
        break;
    }
    else if (hausaufgaben == "Samstag")
    {
        Console.WriteLine("Welche Fächer hast du Hausaufgaben?");
        break;
    }
    else if (hausaufgaben == "Sonntag")
    {
        Console.WriteLine("Welche Fächer hast du Hausaufgaben?");
        break;
    }
    else
    {
        Console.WriteLine("Probiere nochmal den Wochentag einzugeben");
    }
}

string[] fächer = { "Mathe", "Deutsch", "Französisch", "Englisch", "FRW", "TEU", "Wirtschaft", "Informatik", "Sport" };

for (int i = 0; i < fächer.Length; i++)
{
    Console.WriteLine((i + 1) + ") " + fächer[i]);
}
Console.WriteLine("Gib die Nummer des Faches ein das du eintragen willst");
int nummer = int.Parse(Console.ReadLine());

if  (nummer == 1)
{
    Console.WriteLine("Wie lautet der konkrete Auftrag?");
}
else if (nummer == 2)
{
    Console.WriteLine("Wie lautet der konkrete Auftrag?");
}
else if (nummer == 3)
{
    Console.WriteLine("Wie lautet der konkrete Auftrag");
}
else if (nummer == 4)
{
    Console.WriteLine("Wie lautet der konkrete Auftrag");
}
else if (nummer == 5)
{
    Console.WriteLine("Wie lautet der konkrete Auftrag");
}
else if (nummer == 6)
{
    Console.WriteLine("Wie lautet der konkrete Auftrag");

}
else if (nummer == 7)
{
    Console.WriteLine("Wie lautet der konkrete Auftrag");
}
else if (nummer == 8)
{
    Console.WriteLine("Wie lautet der konkrete Auftrag");
}
else if (nummer == 9)
{
    Console.WriteLine("Wie lautet der konkrete Auftrag");
}
else
{
    Console.WriteLine("Diese Nummer gibt es nicht.");
}
string fach = fächer[nummer - 1];
string auftrag = Console.ReadLine();

Console.WriteLine("------------------------------------------");
Console.WriteLine("Am " + hausaufgaben + " in " + fach + ": " + auftrag);
Console.WriteLine("------------------------------------------");