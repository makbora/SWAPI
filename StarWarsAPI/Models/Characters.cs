using System.Text.Json.Serialization;
public class Characters

{
    [JsonPropertyName("results")]
    public List<Character>? Results { get; set; }

    [JsonPropertyName("count")]
    public int? Count { get; set; }

    public Characters()
    {
        
    }
}