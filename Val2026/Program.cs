List<string> votes = [];
var partier = new Dictionary<int, string>
{
{1, "Socialdemokraterna"},
{2, "Kirkdemokraterna"},
{3, "Charliepartiet"},
{4, "Obamakraterna"},
{5, "Moderaterna"}
};

var counts = partier.ToDictionary(value => value.Key, value => 0);

while(true) {
    Console.WriteLine("Vilket parti vill du rösta på?");

    foreach (var value in partier)
    {
        Console.WriteLine($"{value.Key}. {value.Value}");
    }

    string choice = Console.ReadLine();
    if (choice == "q")
    {
        break;
    }

    votes.Add(choice);

    Console.Clear();
}

foreach(string vote in votes)
{
    if (int.TryParse(vote, out int partiNummer) && counts.ContainsKey(partiNummer))
    {
        counts[partiNummer]++;
    }
}
foreach(var parti in partier)
{
    Console.WriteLine(parti.Value + ": " + counts[parti.Key]);
}

Console.ReadLine();