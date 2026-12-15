namespace AudioPool.Models.Dtos;

// Basic song information returned by the API.
public class SongDto : HyperMediaModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public TimeSpan Duration { get; set; }
}