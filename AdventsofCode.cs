static void Print(object? value)
{
    Console.WriteLine(value);
}

// Parse
string[] lines = File.ReadAllLines("174.txt");
int[] numbers = new int[lines.Length];

for (int i = 0; i < lines.Length; i++)
{
    numbers[i] = Int32.Parse(lines[i]);
}

Dictionary<int, int> counts = new();

foreach (int number in numbers)
{
    if (counts.ContainsKey(number))
    {
        counts[number] = counts[number] + 1;
    }
    else
    {
        counts[number] = 1;
    }
}

// find most common
var entries = new List<KeyValuePair<int, int>>(counts);
entries.Sort((a, b) => a.Value.CompareTo(b.Value));

int result = entries[0].Key * entries[1].Key * entries[2].Key;

Console.WriteLine(result);