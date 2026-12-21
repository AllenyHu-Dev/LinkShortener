# Link Shortener

A small URL shortener built with ASP.NET Core Web API (.NET 10) and MySQL, with a single-page HTML frontend for trying it out.

Paste a long `http`/`https` URL, get back a short link, and opening that link redirects to the original. Each visit increments a click counter and logs the visitor's IP.

## Tech stack

- ASP.NET Core Web API (.NET 10)
- MySQL 8.0 via `MySql.Data`
- Vanilla HTML/CSS/JS frontend

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or newer)
- MySQL Server 8.0

### 1. Create the database

```powershell
Get-Content database.sql | mysql -u root -p
```

This creates the `shorturl_ni_allen` database with its tables. The schema is included without any data.

### 2. Configure the connection string & base URL

Edit `short_url_ni_allen_220/appsettings.json` (or override with environment variables / `dotnet user-secrets` so you don't commit real credentials):

```json
{
  "ConnectionStrings": {
    "ShortUrlDb": "data source=localhost;database=shorturl_ni_allen;user id=YOUR_USER;password=YOUR_PASSWORD;"
  },
  "AppSettings": {
    "BaseShortUrl": "https://localhost:44344/api/GetShortURL?short_code="
  }
}
```

The committed `root` / `root` value is for local development only. Use your own credentials and don't commit them.

### 3. Run or debug the API

- **From the terminal:**
  ```powershell
  dotnet run --project short_url_ni_allen_220/short_url_ni_allen_220.csproj
  ```
- **From VS Code (with breakpoints):**
  Press **F5** (uses the `.NET Launch (ASP.NET Core)` configuration in `.vscode/launch.json`).

The API listens on `https://localhost:44344` (and `http://localhost:5000`). If you use a different URL/port, update `AppSettings:BaseShortUrl` in `appsettings.json` and the **API base** field in the frontend.

> If your browser warns about the local HTTPS development certificate, run `dotnet dev-certs https --trust` once.

### 4. Open the frontend

Open `short_url_frontend.html` in a browser.

## API

### Create a short URL

`POST /api/CreateShortURL`

```json
{ "original_url": "https://example.com/a/very/long/path?with=query" }
```

Response (`200`, `text/plain`):

```
https://localhost:44344/api/GetShortURL?short_code=1a2b3c4d
```

Errors return a `4xx`/`5xx` status with a message starting with `Error:`. For example, a non-`http`/`https` URL returns `400`.

### Open a short URL

`GET /api/GetShortURL?short_code=1a2b3c4d`

Returns `302 Found` with a `Location` header pointing to the original URL. Unknown or malformed codes return `400`.

## Known limitations

This is a learning/portfolio project, not production-ready.

- No authentication or rate limiting.
- SQL is built from strings. Input is validated or sanitized first, but the queries are not parameterized.
- The visitor IP comes from `X-Forwarded-For` when present, which clients can spoof unless the API is behind a proxy you control.
- Short codes are the first 8 characters of a GUID, so collisions are possible at scale.
- Local development credentials are placed in `appsettings.json` for convenience; use `dotnet user-secrets` or environment variables for real credentials.
