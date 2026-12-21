var cities = new List<string> {"Jaipur","Mumbai","Delhi"};
Console.WriteLine($"Total Cities:{cities.Count}");
 cities.Add("Surat"); //Add a new city
cities.Remove("Delhi");//Remove a city that existed
foreach (string city in cities)

{
    Console.WriteLine($"-{city}");

}
