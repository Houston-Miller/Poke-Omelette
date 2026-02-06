
PokeApi PokeInfo = new PokeApi();

Console.WriteLine("Enter pokemon ID number of the pokemon you'd like to make an omelette with");
string pokeID = Console.ReadLine() ?? "";

var pokeData = await PokeInfo.GetEggTypeAsync(pokeID);

if (pokeData != null && pokeData.egg_groups.Length > 0)
{
    string eggs = pokeData?.egg_groups[0].name;
    Console.WriteLine($"Your Omelette was made with {eggs} eggs. Enjoy?");
}
else
{
    Console.WriteLine("No pokemon or eggs found with that ID.");
}    
