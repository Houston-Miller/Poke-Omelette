using System.Text.Json;

public class PokeApi
{
    public async Task<PokeResponse?> GetEggTypeAsync(string dexNumber)
    {
        string url = $"https://pokeapi.co/api/v2/pokemon-species/{dexNumber}";

        using HttpClient client = new HttpClient();
        var response = await client.GetAsync(url);

        string content = await response.Content.ReadAsStringAsync();
        var responsedata = JsonSerializer.Deserialize<PokeResponse>(content);

        return responsedata;
    }
}