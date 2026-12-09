using System.Text.Json.Serialization;
public class Character
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }
}