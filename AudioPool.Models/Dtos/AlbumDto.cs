namespace AudioPool.Models.Dtos;

// Basic album information, without nested artists or songs.
public class AlbumDto : HyperMediaModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public DateTime ReleaseDate { get; set; }
    public string? CoverImageUrl { get; set; }
    public string? Description { get; set; }
}