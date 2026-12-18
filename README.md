# Lernperiode 2

## 16.10.2026
### Ziele
- [x] Zahlratespiel erstellen
- [x] Rate-Logik programmieren

### Zusammenfassung
Heute habe ich mit C# ein Zahlratespiel programmiert. Ich habe gelernt, wie man eine zufällige Zahl erstellt und prüft, ob die geratene Zahl zu hoch oder zu tief ist. Mit einer while-Schleife kann man so lange raten, bis die richtige Zahl gefunden wurde. Ich habe länger gebraucht als geplant, weil ich einige Fehler im Code beheben musste.

### Nächstes Mal
- [x] Projektidee auswählen und Funktionen festlegen
- [x] Projekt planen und den Programmaufbau erstellen
- [x] Grundgerüst in C# programmieren
- [x] Erste Funktionen testen und Fehler beheben

Diese Punkte habe ich allgemein gehalten, weil ich mich zu diesem Zeitpunkt noch nicht für ein Projekt entschieden hatte.

---

# Projektauftrag: Einnahmen- und Ausgabenmanager

## Projektidee
Ich möchte mit C# ein Programm entwickeln, mit dem man seine Einnahmen und Ausgaben verwalten kann. So sieht man, wie viel Geld man hat und wofür man es ausgibt.

## Funktionen
- [x] Einnahmen und Ausgaben eintragen
- [x] Kontostand automatisch berechnen
- [x] Monatsübersicht anzeigen
- [ ] Ausgaben nach Kategorien sortieren
- [x] Daten speichern (in einer Datei)
- [x] Menü mit verschiedenen Auswahlmöglichkeiten

---

## 23.10.2026
### Zusammenfassung
Heute habe ich an meinem C#-Kontostandrechner gearbeitet. Ich habe ein Menü erstellt, in dem man Einnahmen und Ausgaben eingeben kann. Ausserdem habe ich gelernt, wie man Benutzereingaben speichert und mit `double` Kommazahlen berechnet.

### Hausaufgabe
- [x] Eine while-Schleife einbauen, damit das Menü nach jeder Auswahl wieder angezeigt wird und das Programm bei Auswahl 4 beendet wird.

### Arbeitspakete für nächstes Mal
- [x] Die Variablen für Einnahmen, Ausgaben und Kontostand so anpassen, dass die eingegebenen Werte gespeichert bleiben und bei Auswahl 2 angezeigt werden.
- [x] Bei Auswahl 3 die Einnahmen, Ausgaben und den verbleibenden Kontostand übersichtlich ausgeben (als Monatsansicht).
- [x] Prüfen, ob die Benutzereingaben gültig sind, Kommazahlen mit double ermöglichen und verschiedene Eingaben testen.

### Zusammenfassung Hausaufgabe
Ich habe einen Kontostandrechner in C# mit einem Menü und einem `switch` geschrieben. Als Hausaufgabe habe ich eine while-Schleife eingebaut. Dafür habe ich die Variable `auswahl` ganz oben mit `0` erstellt und das Menü und den `switch` in `while (auswahl != 4)` gesetzt. So erscheint das Menü nach jeder Auswahl wieder, und bei `4` wird das Programm beendet.

---

## 30.10.2026
### Zusammenfassung
Heute habe ich an meinem Kontostandrechner in C# gearbeitet. Ich habe mithilfe von Listen mehrere Einträge gespeichert. Damit habe ich den Kontostand bei Option 2 und eine Monatsübersicht mit for-Schleife und if bei Option 3 programmiert. Ausserdem habe ich Fehlermeldungen behoben und angefangen, Benutzereingaben mit TryParse zu prüfen.

### Nächstes Mal
- [x] Statt „Monat 1“ den Monatsnamen anzeigen, wie zum Beispiel „Januar“
- [x] TryParse bei Menü, Einnahme und Ausgabe einbauen und testen
- [x] TryParse bei case 3 einbauen und verschiedene Eingaben testen
- [x] for-Schleife und if üben und die Monatsübersicht erweitern
- [x] Ausgabe verschönern mit Monatsnamen und zwei Kommastellen

## 06.11.2026
### Zusammenfassung
In dieser Sitzung habe ich an meinem Kontostandrechner in C# gearbeitet. Zuerst habe ich mit einem Array den Monatsnamen statt der Zahl angezeigt. Weil Arrays bei 0 anfangen, musste ich `monat - 1` schreiben.

Danach habe ich die restlichen Aufträge umgesetzt. Alle Eingaben verwenden jetzt TryParse statt Convert, damit das Programm bei falschen Eingaben nicht abstürzt. Die Monatsübersicht zeigt jetzt an, wenn es keine Einträge gibt, nennt die grösste Ausgabe und warnt bei einem negativen Kontostand. Beträge werden mit `ToString("F2")` immer mit zwei Kommastellen angezeigt.

### Kennenlernen
- [ ] Ich möchte Methoden kennenlernen

### Nächstes Mal
- [ ] Eine TryParse-Schleife löschen und ohne Hilfe neu schreiben
- [ ] Einnahme und Ausgabe in zwei getrennte Menüpunkte aufteilen
- [ ] Jahresübersicht mit allen 12 Monaten als neuen Menüpunkt einbauen
- [ ] Methoden lernen und die TryParse-Schleifen in eine Methode auslagern

---

## 13.11.2026 – Cisco Networking Basics (Module 2–4)
### Zusammenfassung
Heute habe ich an Cisco Networking Basics (Cybersecurity) gearbeitet. Ich konnte mich sehr gut konzentrieren und bin weit gekommen: Ich habe drei Module abgeschlossen. Ich habe gelernt, wie man ein Heimnetzwerk einrichtet, und habe den Test gemacht. Schwierigkeiten hatte ich mit Kabel- und DSL-Verbindungen.

### Nächstes Mal
Diese Arbeitspakete habe ich heute nicht gemacht. Ich mache sie nächstes Mal:
- [ ] Einnahme und Ausgabe in zwei getrennte Menüpunkte aufteilen
- [ ] Methoden lernen
- [ ] Ausgaben nach Kategorien sortieren
- [ ] Eine TryParse-Schleife löschen und ohne Hilfe neu schreiben

## Hausaufgaben
- [x] Daten speichern (in einer Datei)

---

## 20.11.2026 – Daten in einer Datei speichern

### Zusammenfassung
Bisher waren alle Einträge nach dem Beenden des Programms weg. Heute habe ich eingebaut, dass die Einträge in einer Textdatei (daten.txt) gespeichert und beim nächsten Start wieder geladen werden.

### Speichern
Wenn man bei Option 1 einen Eintrag macht, wird er als neue Zeile in die Datei geschrieben. Die Werte sind mit `;` getrennt.

```csharp
string neueZeile = monat + ";" + nameEinnahme + ";" + einnahme + ";" + nameAusgabe + ";" + ausgabe;
File.AppendAllText(dateiPfad, neueZeile + Environment.NewLine);
```

`AppendAllText` hängt die Zeile unten an die Datei an. So bleiben die alten Einträge erhalten.

### Laden
Beim Start prüft das Programm mit `File.Exists`, ob die Datei bereits existiert. Dann liest es alle Zeilen und teilt jede Zeile mit `Split(';')` in 5 Teile auf. Die Teile werden wieder in die Listen eingefügt.

```csharp
string[] teile = zeile.Split(';');
monate.Add(int.Parse(teile[0]));
einnahmenNamen.Add(teile[1]);
```

### Schwierigkeiten
Wenn man ein Semikolon im Namen eingibt, wird die Zeile fehlerhaft gespeichert. Deshalb ersetze ich mit `Replace(";", ",")` jedes Semikolon durch ein Komma.

### Was ich gelernt habe
- Mit `File.AppendAllText` etwas in eine Datei schreiben
- Mit `File.ReadAllLines` eine Datei lesen
- Mit `Split` einen Text in Teile aufteilen

### Nächstes Mal
- [ ] Einnahme und Ausgabe in zwei getrennte Menüpunkte aufteilen
- [x] Methoden lernen
- [ ] Ausgaben nach Kategorien sortieren
- [ ] Eine TryParse-Schleife löschen und ohne Hilfe neu schreiben

*20.11.2026*
## Heute

Heute habe ich mir ein neues Ziel gesetzt: Ich möchte jede Woche ein kleines Mini-Projekt umsetzen, um das Gelernte anzuwenden und am Jahresende eine grosse Sammlung an Projekten zu haben. Das README habe ich in einem separaten Repository erstellt, das als Mini-Projekte gekennzeichnet ist. Die Arbeitspakete verschiebe ich auf nächstes Mal und mache stattdessen eine Aufgabe als Hausaufgabe. Ausserdem habe ich mich mit Methoden beschäftigt und dazu dieses YouTube-Video angeschaut: https://www.youtube.com/watch?v=IPpEefuFiVM

- [x] Ausgaben nach Kategorien sortieren
- [x] Eine TryParse-Schleife löschen und ohne Hilfe neu schreiben
- [x] Einnahme und Ausgabe in zwei getrennte Menüpunkte aufteilen
- [x] Listen für Einnahmen und Ausgaben erstellt, die jeweils Monat, Name und Betrag speichern

# Hausaufgaben
- [x] Mein Mini-Projekt fertigstellen

# Zusammenfassung
Mein Zahlenspiel ist jetzt besser. Wenn man etwas Falsches eingibt, zum Beispiel einen Buchstaben, sagt das Programm einfach, dass es keine Zahl ist, und stürzt nicht ab. Das Spiel zählt die Versuche und zeigt am Ende an, wie viele Versuche man gebraucht hat.

# Nächstes Mal
- [ ] Mein Projekt prüfen und schauen, dass ich fertig werde. Damit kann ich ein grösseres Mini-Projekt starten
- [ ] Prüfe alle Benutzereingaben mit TryParse, damit das Programm bei falschen Eingaben nicht abstürzt.

## Zusammenfassung Heute
Das Programm ist ein Kontostandrechner, bei dem man Einnahmen und Ausgaben getrennt mit Monat, Name und Betrag in eigene Listen eingibt. Alle Einträge werden in `daten.txt` gespeichert und beim Start wieder geladen. Man kann sich den Kontostand oder eine Monatsübersicht anzeigen lassen. Falsche Eingaben muss man wiederholen.


## Reflexion

Bei meinem Projekt habe ich ein Programm für Einnahmen und Ausgaben programmiert. Man kann damit eintragen, wie viel Geld man bekommt und wofür man es ausgibt, und das Programm rechnet den Kontostand aus. Am Anfang wusste ich noch nicht genau, wie ich das Programm aufbauen soll. Mein erstes Menü hat nach einer Eingabe aufgehört und das Programm ist bei falschen Eingaben abgestürzt. Mit etwas Hilfe konnte ich die Fehler aber beheben und das Programm fertigstellen. Ich habe bei diesem Projekt gelernt, wie man mit Listen mehrere Einträge speichert und den Kontostand und eine Monatsübersicht berechnet. Ausserdem habe ich gelernt, Eingaben mit TryParse zu prüfen und die Daten in einer Datei zu speichern, damit sie beim nächsten Start noch da sind. Ich musste auch selber überlegen, welche Funktionen mein Programm haben soll. Insgesamt bin ich mit meinem Projekt zufrieden, weil ich am Anfang nur ein kleines Menü hatte und am Schluss ein Programm, das Einnahmen und Ausgaben mit Monat und Jahr speichert. Ich habe gemerkt, dass man ein Programm am besten Schritt für Schritt erweitert und jeden Teil testet.








## Neues Mini-Projekt

                 

## Hausaufgabe
- [x] Neues Mini-Projekt anfangen
- [x] Jahr hinzufügen

# Zusammenfassung
Ich habe an meinem Programm die Jahre hinzugefügt, sodass man eingeben kann, wann die Ausgaben oder Einnahmen anfallen. Als Mini-Projekt entwickle ich einen Hausaufgabenplaner, damit ich meine Hausaufgaben besser planen kann, weil ich im Zeitmanagement bei Prüfungen und Hausaufgaben noch nicht gut bin.

## 04.12.2026
# Zusammenfassung

In dieser heutigen Sitzung habe ich an meinem Hausaufgaben-Planer in C# gearbeitet. Zuerst habe ich eine `while`-Schleife gebaut die nach einem Wochentag fragt. Dabei ist eine Endlosschleife entstanden weil `Console.ReadLine()` nicht in der Schleife stand. Diesen Fehler habe ich gefunden und behoben. Danach habe ich ein Array mit meinen Schulfächern erstellt und es mit einer `for`-Schleife als nummerierte Liste ausgegeben. Zum Schluss kann man eine Nummer eingeben. Ich habe gelernt sie mit `int.Parse()` in eine Zahl umzuwandeln und mit `fächer[nummer - 1]` das richtige Fach aus dem Array zu holen. Am Ende gibt das Programm den Wochentag das Fach und den Auftrag zusammen aus. Jedoch bin ich noch nicht fertig.

## Nächstes Mal
- [x] Mehrere Fächer eintragen: Nächstes Mal will ich eine Schleife bauen, damit man mehrere Hausaufgaben nacheinander eintragen kann, bis man 0 eingibt.
- [x] Ich will das man die Zeit eingeben kann wan man Zeit hat um den Auftrag zu machen.

## Hausaufgaben
- [x] Ich möchet mit dem Advent of Code ausprobieren und mindestens ein Auftrag vollständig lösen.

**10.12.2026**
Zusammenfassung 
Für den ersten Auftrag habe ich ein Programm kopiert. Es liest Zahlen aus 174.txt, zählt sie mit einem Dictionary und multipliziert die drei häufigsten.

Für den zweiten Auftrag habe ich a und b in der Sortierung getauscht. So findet das Programm die drei seltensten Zahlen.
Ich habe den Code kopiert doch eine analyse gemacht das ich den code sicher verstehe

## Analyse


File.ReadAllLines("174.txt")
Liest jede Zeile der Datei als Text ein.

int[] numbers = new int[lines.Length]
Erstellt ein Array für die Zahlen.

numbers[i] = Int32.Parse(lines[i])
Wandelt jede Zeile in eine Zahl um.

Dictionary<int, int> counts
Speichert jede Zahl und wie oft sie vorkommt.

if (counts.ContainsKey(number))
Gibt es die Zahl schon, kommt +1 dazu. Sonst wird sie mit 1 eingetragen.

new List<KeyValuePair<int, int>>(counts)
Macht aus dem Dictionary eine Liste, damit man sie sortieren kann.

entries.Sort((a, b) => b.Value.CompareTo(a.Value))
Sortiert von häufig nach selten.

entries[0].Key * entries[1].Key * entries[2].Key
Multipliziert die ersten drei Zahlen.

Console.WriteLine(result)
Gibt das Ergebnis aus.

Auftrag 2: a.Value.CompareTo(b.Value) sortiert von selten nach häufig. So werden die drei seltensten Zahlen multipliziert.

# Zusammenfassung **11.12.2026**

Heute habe ich an meinem Hausaufgaben-Planer weitergearbeitet. Zuerst habe ich eine Schleife eingebaut, damit man mehrere Hausaufgaben nacheinander eintragen kann, bis man 0 eingibt. Danach habe ich eingebaut, dass man bei jedem Auftrag den Tag und die Uhrzeit eingeben kann, an denen man Zeit dafür hat. Gut gelungen ist mir, dass ich meine Ideen selbst geplant und in klare Arbeitspakete aufgeteilt habe. Auch die Liste mit den Wochentagen habe ich fast allein richtig erstellt.

## Hausaufgabe

- [x] Begrüßung mit Namen: Am Anfang gibt man seinen Namen ein und das Programm begrüßt einen damit.
- [x] Nummerierte Liste: Die Hausaufgaben werden am Schluss mit 1), 2), 3) ausgegeben.

## Nächstes Mal

- [x] Dauer eingeben: Bei jedem Auftrag kann man eingeben, wie viele Minuten man dafür braucht.
- [x] Gesamtzeit anzeigen: Am Schluss rechnet das Programm aus, wie lange alle Hausaufgaben zusammen dauern.
- [x] Wichtigkeit eintragen: Bei jedem Auftrag kann man eingeben, ob er wichtig oder normal ist.
- [x] Anzahl anzeigen: Am Schluss wird angezeigt, wie viele Hausaufgaben man eingetragen hat.


# Zusammenfassung **18.12.2026**

Heute habe ich meinen Hausaufgaben-Planer fertig gemacht. Zuerst habe ich bei der Begrüssung ein Leerzeichen hinzugefügt, weil sonst „HalloMax“ statt „Hallo Max“ ausgegeben wurde. Danach habe ich die Hausaufgaben und die Arbeitspakete umgesetzt.

Für die nummerierte Liste habe ich eine Variable `zähler` erstellt, die bei 1 anfängt und in der `foreach`-Schleife jedes Mal um 1 grösser wird. Bei jedem Auftrag kann man jetzt eingeben, wie viele Minuten man braucht. Mit `int.TryParse` und einer `while`-Schleife muss man es nochmal versuchen, wenn man keine Zahl eingibt. Die Minuten werden in `gesamtMinuten` zusammengezählt und am Schluss als Gesamtzeit ausgegeben. Die Wichtigkeit („wichtig“ oder „normal“) habe ich gleich geprüft wie die Wochentage. Die Anzahl der Hausaufgaben zeige ich mit `einträge.Count` an.

Ich habe dabei Hilfe bekommen, aber ich habe mir jede neue Zeile angeschaut, damit ich verstehe, was sie macht.

## Was gut gelaufen ist
Gut gelaufen ist, dass ich heute alle offenen Punkte erledigen konnte und mein Hausaufgaben-Planer jetzt fertig ist. Den Fehler mit dem fehlenden Leerzeichen bei „Hallo“ habe ich selbst bemerkt. Ausserdem habe ich gemerkt, dass die neuen Eingaben gleich funktionieren wie meine Wochentag-Schleife. Die Abfrage für die Wichtigkeit ist zum Beispiel fast gleich aufgebaut. Das hat mir gezeigt, dass ich so eine Schleife immer wieder verwenden kann.

## Was nicht so gut gelaufen ist
Nicht so gut gelaufen ist, dass ich den neuen Code nicht selbst geschrieben habe, sondern Hilfe bekommen habe. Ich verstehe die Zeilen, aber ich hätte sie noch nicht ganz allein schreiben können. Vor allem beim Zusammenzählen der Minuten mit `gesamtMinuten` musste ich zuerst überlegen, warum die Variable vor der Schleife stehen muss. Nächstes Mal möchte ich mindestens einen Teil zuerst selbst versuchen, bevor ich Hilfe hole.

## Nächstes Mal
- [ ] Gesamtzeit in Stunden und Minuten anzeigen (z. B. 1 h 30 min)
- [ ] Wichtige Hausaufgaben am Schluss zuerst anzeigen
- [ ] Die Hausaufgaben in einer Datei speichern, wie beim Kontostandrechner
      
