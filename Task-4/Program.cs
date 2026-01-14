
using Task_4;

Country country = new(
    "Tajikistan",
    "Dushanbe",
    9537645,
    "Tajik"
);

Console.WriteLine($"Country Name: {country.GetName()}");
Console.WriteLine($"Capital: {country.GetCapital()}");
Console.WriteLine($"Population: {country.GetPopulation():N0}");
Console.WriteLine($"Official Language: {country.GetOfficialLanguage()}");