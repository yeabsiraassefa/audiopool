using AudioPool.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using AudioPool.Repositories.Interfaces;
using AudioPool.Services;
using AudioPool.Services.Interfaces;


var builder = WebApplication.CreateBuilder(args);

// Enable standard JSON error responses.
builder.Services.AddProblemDetails();


// Supply these implementations when a constructor asks for the interfaces.
// Scoped services are reused within a single HTTP request.
builder.Services.AddScoped<IGenreRepository, GenreRepository>();
builder.Services.AddScoped<IGenreService, GenreService>(); // When a constructor asks for IGenreService, provide a GenreService object.
builder.Services.AddScoped<IArtistRepository, ArtistRepository>();
builder.Services.AddScoped<IArtistService, ArtistService>();
builder.Services.AddScoped<IAlbumRepository, AlbumRepository>();
builder.Services.AddScoped<IAlbumService, AlbumService>();
builder.Services.AddScoped<ISongRepository, SongRepository>();
builder.Services.AddScoped<ISongService, SongService>();

// Read our conncetion string from appsettings.json
var connectionString = builder.Configuration
    .GetConnectionString("AudioPool")
    ?? throw new InvalidOperationException("AudioPool connection string is missing.");

// Build a path that keeps the database in the WebApi root folder.
var sqliteConnection = new SqliteConnectionStringBuilder(connectionString);

// This combined the applications root folder with audiopool.db 
sqliteConnection.DataSource = Path.Combine(
    builder.Environment.ContentRootPath,
    sqliteConnection.DataSource);

// Register the context with dependency injection and use SQLite.
// we tell .NET how to provide a database context whenever our code needs one.
builder.Services.AddDbContext<AudioPoolDbContext>(options => options.UseSqlite(sqliteConnection.ConnectionString));

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Catch unexpected errors from later middleware and controllers.
// Return a generic HTTP 500 response without exposing internal details.
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
