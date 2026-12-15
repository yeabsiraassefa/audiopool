namespace AudioPool.Models.Entities;

// Represents a genre stored in the database.
public class Genre
{
    // Primary key identifying the genre.
    public int Id { get; set; }

    public string Name { get; set; } = "";

    // Records creation and later modifications.
    public DateTime DateCreated { get; set; }
    public DateTime? DateModified { get; set; }
    public string? ModifiedBy { get; set; }

    // Artists linked to this genre through ArtistGenre.
    public ICollection<Artist> Artists { get; set; } = new List<Artist>();
}