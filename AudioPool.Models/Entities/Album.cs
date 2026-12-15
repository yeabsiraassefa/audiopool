namespace AudioPool.Models.Entities;

public class Album
{
    // Identifies each album in the database.
    public int Id { get; set; }

    public string Name { get; set; } = "";
    public DateTime ReleaseDate { get; set; }

    // Optional album details.
    public string? CoverImageUrl { get; set; }
    public string? Description { get; set; }

    // Records when the album was created and last modified.
    public DateTime DateCreated { get; set; }
    public DateTime? DateModified { get; set; }
    public string? ModifiedBy { get; set; }

    // Many-to-many: an album can have multiple artists,
    // and an artist can have multiple albums.
    public ICollection<Artist> Artists { get; set; } = new List<Artist>();

    // One-to-many: an album contains multiple songs,
    // but each song belongs to one album in this assignment.
    public ICollection<Song> Songs { get; set; } = new List<Song>();
}