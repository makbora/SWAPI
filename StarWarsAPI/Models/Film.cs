using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text;

public class Film
{
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("episode_id")]
    public int? EpisodeId { get; set; }

    [JsonPropertyName("release_date")]
    public string? ReleaseDate { get; set; }

    [JsonPropertyName("characters")]
    public List<string>? CharacterIds { get; set; }

    public Dictionary<string, Character> Characters { get; set; }

    public Film()
    {
        Characters = new Dictionary<string, Character>();
    }

    public String getFilmDetails(int maxCharacters = 4)
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"Title: {Title}");
        sb.AppendLine($"Episode ID: {EpisodeId}");
        sb.AppendLine($"Release Date: {ReleaseDate}");
        if(Characters.Count > 0)
        {
            sb.AppendLine("Characters:");
            for(int i=0; i<maxCharacters && i<Characters.Count; i++)
            {
                var character = Characters.ElementAt(i).Value;
                sb.AppendLine($"- {character.Name}");
            }
        }
        return sb.ToString();
    }
}