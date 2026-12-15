# AudioPool

AudioPool is a music catalogue API built with ASP.NET Core, Entity Framework Core and SQLite. It manages artists, albums, songs and genres. You can browse genres without a token. Creating a genre requires an `api-token` header.

## Run locally

Install the .NET 10 SDK. From the solution directory, run these commands in Bash or Zsh. The server runs in the background so the example requests can use the same shell and token.

```bash
dotnet tool restore
dotnet restore AudioPool.slnx
dotnet ef database update --project AudioPool.Repositories --startup-project AudioPool.WebApi
export AUDIOPOOL_API_TOKEN="$(openssl rand -hex 32)"
dotnet run --project AudioPool.WebApi --launch-profile http &
api_pid=$!
```

The migration creates `AudioPool.WebApi/AudioPool.db`. To load the sample catalogue, run the following once against a fresh database with the SQLite CLI installed.

```bash
sqlite3 AudioPool.WebApi/AudioPool.db < AudioPool.WebApi/initial.sql
```

## Try the API

Once the server is listening, list the genres.

```bash
curl http://localhost:5188/api/genres
```

Create a genre in the same terminal.

```bash
curl -i http://localhost:5188/api/genres \
  -H "api-token: $AUDIOPOOL_API_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"name":"Chamber Pop"}'
```

Omit the token header to check the `401 Unauthorized` response. The shared token is a simple access check for local development.

Stop the background server with `kill "$api_pid"` when you finish.

## Follow a request

A request to `GET /api/genres` passes through [GenresController](AudioPool.WebApi/Controllers/GenresController.cs), [GenreService](AudioPool.Services/GenreService.cs) and the [genre repository](AudioPool.Repositories/GenreRepostiory.cs). [AudioPoolDbContext](AudioPool.Repositories/AudioPoolDbContext.cs) maps the catalogue to SQLite. The [models project](AudioPool.Models/) separates database entities from request and response types.
