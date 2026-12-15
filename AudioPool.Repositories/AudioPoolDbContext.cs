using AudioPool.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AudioPool.Repositories;

public class AudioPoolDbContext : DbContext {
    // Receives configuration, including which database to connect to.
    public AudioPoolDbContext(
        DbContextOptions<AudioPoolDbContext> options) : base(options)
    {
    }

    // Each DbSet gives us access to an entity's database table.
    public DbSet<Genre> Genres { get; set; }
    public DbSet<Artist> Artists { get; set; }
    public DbSet<Album> Albums { get; set; }
    public DbSet<Song> Songs { get; set; }

    // we describe the realtionshið
    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);

        // Many-to-Many: artists and genres
        // Match the linking table and column names in initial.sql
        modelBuilder.Entity<Artist>()
            .HasMany(artist => artist.Genres)
            .WithMany(genre => genre.Artists)
            .UsingEntity<Dictionary<string, object>>(
                "ArtistGenre",
                // Foregin key pointing to the genres table
                link => link.HasOne<Genre>()
                    .WithMany()
                    .HasForeignKey("GenresId"),
                // Foreign key pointing to the Artists table
                link => link.HasOne<Artist>()
                    .WithMany()
                    .HasForeignKey("ArtistsId"),
                link =>
                {
                    // The same artist-genre pair cannot appear twice
                    link.HasKey("ArtistsId", "GenresId");
                });
        // An album has mnay artists; an artist has many albums
        modelBuilder.Entity<Album>()
            .HasMany(album => album.Artists)
            .WithMany(artist => artist.Albums)
            // string : keys are text such as albumsid and object: the values can hold differnt types, including integers
            .UsingEntity<Dictionary<string, object>>(
                "AlbumArtist", // name of linking entity (data base table name)
                // Foregin key point to the artists table
                link => link.HasOne<Artist>()
                    .WithMany()
                    .HasForeignKey("ArtistsId"),
                // Foregin key is pointing to the Albums table
                link => link.HasOne<Album>()
                    .WithMany()
                    .HasForeignKey("AlbumsId"),
                
                link => 
                {
                    // The same album-artist pair cannot appear twice
                    link.HasKey("AlbumsId", "ArtistsId");
                });

    // One-to-many: each song belongs to one album.
    modelBuilder.Entity<Song>()
        .HasOne(song => song.Album)
        .WithMany(album => album.Songs)
        .HasForeignKey(song => song.AlbumId)
        // Deleting an album also deletes its songs.
        .OnDelete(DeleteBehavior.Cascade);
    }
}