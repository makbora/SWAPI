using System.Text;

const String url = "https://swapi.dev/api/";

HttpClient client = new HttpClient();

client.BaseAddress = new Uri(url);

FilmClient filmClient = new FilmClient(client);

Films films = await filmClient.GetFilmsAsync();

/*foreach(var film in films.Results)
{
    Console.WriteLine(film.getFilmDetails());
}*/

await filmClient.PopulateFilmCharactersAsync(films);

foreach(var film in films.Results)
{
    Console.WriteLine(film.getFilmDetails());
}

Console.WriteLine(films.getOverlappingCharacters(3, 4));

Console.WriteLine("Original Trilogy Overlapping Characters:");
StringBuilder sb = new StringBuilder();
List<Film> originalTrilogyFilms = films.Results.Where(f => f.EpisodeId == 4 || f.EpisodeId == 5 || f.EpisodeId == 6).ToList();

originalTrilogyFilms[0].Characters.Values.ToList().ForEach(c1 =>
{
    if (originalTrilogyFilms[1].Characters.Values.Any(c2 => c2.Name == c1.Name) &&
        originalTrilogyFilms[2].Characters.Values.Any(c3 => c3.Name == c1.Name))
    {
        sb.AppendLine($"- {c1.Name}");
    }
});


Console.WriteLine(sb.ToString());