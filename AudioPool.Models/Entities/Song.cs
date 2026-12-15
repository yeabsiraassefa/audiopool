namespace AudioPool.Models.Entities;

public class Song
{
    // Identifies each song in the database.
    public int Id { get; set; }

    public string Name { get; set; } = "";

    // Stores the song's length, for example 00:05:20.
    public TimeSpan Duration { get; set; }

    // Records when the song was created and last modified.
    public DateTime DateCreated { get; set; }
    public DateTime? DateModified { get; set; }
    public string? ModifiedBy { get; set; }

    // Foreign key: identifies the album this song belongs to.
    public int AlbumId { get; set; }

    // Allows our C# code to access the related album object.
    // EF Core can populate this property when we load the album.
    public Album Album { get; set; } = null!;
}