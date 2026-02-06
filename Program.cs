
PokeApi PokeInfo = new PokeApi();

Console.WriteLine("Enter pokemon ID number of the pokemon you'd like to make an omelette with");
string pokeID = Console.ReadLine() ?? "";

var eggGroup = await PokeInfo.GetEggTypeAsync(pokeID);

Console.WriteLine($"Your Omelette was made with {eggGroup} eggs. Enjoy?");
