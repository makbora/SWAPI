using System.Text.Json;
public class FilmClient
{
    private readonly HttpClient _client;

    public Films? films { get; set; }

    public FilmClient(HttpClient client)
    {
        _client = client;
    }

    public async Task<Films?> GetFilmsAsync()
    {
        var response = await _client.GetStringAsync("films");
        films = JsonSerializer.Deserialize<Films>(response);
        return films;
    }

    public async Task<String> PopulateFilmCharactersAsync(Films films)
    {
        if (films.Results == null)
        {
            return "Bad Request: No film results found.";
        }

        foreach (var film in films.Results)
        {
            await GetFilmCharactersAsync(film);
        }
        return "All film characters populated successfully.";
    }

    public async Task<Film?> GetFilmAsync(int id)
    {
        var response = await _client.GetStringAsync($"films/{id}");
        var film = JsonSerializer.Deserialize<Film>(response);
        return film;
    }

    public async Task<String> GetFilmCharactersAsync(Film film)
    {
        if (film.CharacterIds == null)
        {
            return "Bad Request: No character IDs found for the film.";
        }

        foreach (var characterId in film.CharacterIds)
        {
            var response = await _client.GetStringAsync(characterId);
            var character = JsonSerializer.Deserialize<Character>(response);
            int id=int.Parse(characterId.Split('/').Where(s => !string.IsNullOrEmpty(s)).Last());
            if (character != null)
            {
                film.Characters.Add(id, character);
            }
        }
        return "Character details populated successfully.";
    }
}