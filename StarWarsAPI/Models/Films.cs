using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text;
public class Films
{
    [JsonPropertyName("results")]
    public List<Film>? Results { get; set; }

    [JsonPropertyName("count")]
    public int? Count { get; set; }


    public Films()
    {
    }

    public String getOverlappingCharacters(int episodeId1, int episodeId2)
    {
        var film1 = Results?.FirstOrDefault(f => f.EpisodeId == episodeId1);
        var film2 = Results?.FirstOrDefault(f => f.EpisodeId == episodeId2);

        if (film1 == null || film2 == null)
        {
            return "One or both films not found.";
        }

        var overlappingCharacters = film1.Characters.Values
            .Where(c => film2.Characters.Values.Any(c2 => c2.Name == c.Name))
            .Select(c => c.Name)
            .ToList();
        
        StringBuilder sb = new StringBuilder();
        if(overlappingCharacters.Count > 0)
        {
            sb.AppendLine($"Overlapping characters between Episode {episodeId1} and Episode {episodeId2}:");
            foreach (var character in overlappingCharacters)
            {
                sb.AppendLine($"- {character}");
            }
        }
        else
        {
            sb.AppendLine($"No overlapping characters found between Episode {episodeId1} and Episode {episodeId2}.");
        }

        return sb.ToString();
    }
}