namespace AudioPool.Models.Entities;

public class Artist
{
    // Identifies each artist in the database.
    public int Id { get; set; }

    public string Name { get; set; } = "";

    // These details are optional, so null is allowed.
    public string? Bio { get; set; }
    public string? CoverImageUrl { get; set; }

    // Matches the column name used in the supplied SQL script.
    public DateTime DateOfStart { get; set; }

    // Records when the artist was created and last modified.
    public DateTime DateCreated { get; set; }
    public DateTime? DateModified { get; set; }
    public string? ModifiedBy { get; set; }

    // Many-to-many: an artist can have several genres,
    // and each genre can belong to several artists.
    public ICollection<Genre> Genres { get; set; } = new List<Genre>();

    // Many-to-many: an artist can have several albums,
    // and an album can involve several artists.
    public ICollection<Album> Albums { get; set; } = new List<Album>();
}