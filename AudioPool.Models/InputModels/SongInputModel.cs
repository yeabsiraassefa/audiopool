using System.ComponentModel.DataAnnotations;

namespace AudioPool.Models.InputModels;

public class SongInputModel
{
    [Required]
    [MinLength(3)]
    public string Name { get; set; } = "";

    // Song length, such as "00:03:45".
    [Required]
    public TimeSpan? Duration { get; set; }

    // Identifies the album the song should belong to.
    [Required]
    public int? AlbumId { get; set; }
}