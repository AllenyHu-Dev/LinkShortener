# Link Shortener

A small URL shortener built with ASP.NET Web API (.NET Framework) and MySQL, with a single-page HTML frontend for trying it out.

Paste a long `http`/`https` URL, get back a short link, and opening that link redirects to the original. Each visit increments a click counter and logs the visitor's IP.

## Tech stack

- ASP.NET Web API 2 (.NET Framework), hosted with IIS Express
- MySQL 8.0 via `MySql.Data`
- Vanilla HTML/CSS/JS frontend

## Getting started

### Prerequisites

- Visual Studio 2022 or later with the **ASP.NET and web development** workload
- MySQL Server 8.0

### 1. Create the database

```bash
mysql -u root -p < database.sql
```

This creates the `shorturl_ni_allen` database with its tables. The schema is included without any data.

### 2. Configure the connection string

Edit `short_url_ni_allen_220/Modules/mdlVarConst.cs`:

```csharp
public static string connection_string =
    "data source=localhost;database=shorturl_ni_allen;user id=YOUR_USER;password=YOUR_PASSWORD;";
```

The committed `root` / `root` value is for local development only. Use your own credentials and don't commit them.

### 3. Run the API

Open `short_url_ni_allen_220.slnx` in Visual Studio, restore NuGet packages, and press **F5**. The API is expected at `https://localhost:44344`. If IIS Express picks a different port, update the **API base** field in the frontend.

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
- The base URL in the create response is hardcoded to `https://localhost:44344`.
- The visitor IP comes from `X-Forwarded-For` when present, which clients can spoof unless the API is behind a proxy you control.
- Short codes are the first 8 characters of a GUID, so collisions are possible at scale.
- Database credentials live in source for local convenience.
