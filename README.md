# NoteWithAKey!

A lightweight full-stack web application for saving and retrieving temporary text notes protected by a randomly generated 20-character key.

> **Status:** Live MVP backed by PostgreSQL (Entity Framework Core). Notes persist across server restarts and expire automatically after 24 hours.

## Live Demo

- **Frontend (GitHub Pages):** https://29lisek92.github.io/NoteWithAKey/
- **Backend API (MonsterASP.NET):** https://notewithakey.doasp.net

## Features

- **Cryptographic Key Generation:** Generates a 20-character access key using `RandomNumberGenerator.GetString`.
- **Peppered Key Hashing:** Keys are hashed with HMAC-SHA256 using a server-side secret pepper (`Security:Pepper`) before storage.
- **Persistent Storage:** Notes are stored in PostgreSQL via Entity Framework Core (`Npgsql`) with a unique index on the hashed key.
- **Private Retrieval:** Notes are fetched via `POST /api/text/read` so the key is sent in the request body instead of the URL, with `Cache-Control: no-store` on read responses.
- **24-Hour Expiration:** Notes automatically expire and are removed after 24 hours by a background worker (`BackgroundService` + `PeriodicTimer`).
- **API Protection:**
  - Per-IP rate limiting (`FixedWindowRateLimiter` – 10 requests per minute, returns `429 Too Many Requests`).
  - Payload validation (`5000` character maximum note length).
  - Global exception handling (`IExceptionHandler`) that returns safe error responses without leaking internal details.
- **Frontend UX:**
  - One-click clipboard copy for generated keys (using the Clipboard API).
  - Client-side validation for empty notes/keys and clear feedback for `400`, `404`, and `429` responses.
  - Dark / light theme toggle.

## Tech Stack

- **Backend:** C#, ASP.NET Core Web API (.NET), Entity Framework Core, PostgreSQL (`Npgsql`), Scalar (OpenAPI)
- **Frontend:** Angular, TypeScript, SCSS
- **Hosting:** MonsterASP.NET (API with HTTPS & PostgreSQL) & GitHub Pages (frontend)

## Project Structure

```text
NoteWithAKey/
├── backend/   # ASP.NET Core Web API
└── frontend/  # Angular standalone client
```

## API Endpoints

| Method | Route | Description |
| --- | --- | --- |
| `POST` | `/api/text` | Saves a note (`{ "textContent": "..." }`) and returns `201 Created` with `{ id, textPassword, createdAt }`. |
| `POST` | `/api/text/read` | Retrieves a note (`{ "password": "..." }`) and returns `200 OK` with `{ textContent, createdAt }`, or `404` if not found/expired. |

## Running Locally (HTTPS)

Both the backend and frontend run over **HTTPS** locally (which also matches production and lets the browser Clipboard API work properly).

### 1. Trust the .NET HTTPS Dev Certificate (first time only)

```bash
dotnet dev-certs https --trust
```

*(On Linux, if `--trust` isn't supported for your browser, you may need to click through the self-signed certificate warning the first time you open `https://localhost:7230`.)*

### 2. Start the Backend

The API requires a secret pepper (`Security:Pepper`) for HMAC-SHA256 hashing and a PostgreSQL connection string (`ConnectionStrings:DefaultConnection`). Store both locally with .NET User Secrets so they are never committed to Git:

```bash
cd backend/NoteWithAKey.Api
dotnet user-secrets init
dotnet user-secrets set "Security:Pepper" "<your-long-random-secret>"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" 'Host=YOUR_HOST;Port=5432;Database=YOUR_DB;Username=YOUR_USER;Password=YOUR_PASS;SSL Mode=Prefer;'
dotnet ef database update
dotnet run
```

- Use single quotes (`'...'`) around the connection string in Bash if your password contains `!`.
- When connecting from your local machine to a MonsterASP.NET PostgreSQL database, enable **Remote Access** and use the public host (`dbXXXX.public.databaseasp.net`).
- By default, the API runs at `https://localhost:7230` (with Scalar API docs available at `https://localhost:7230/scalar/v1` in Development).

### 3. Start the Frontend

Make sure `frontend/src/environments/environment.development.ts` points to your local API:

```ts
export const environment = {
  apiUrl: 'https://localhost:7230/api/text',
};
```

Then install dependencies and start the dev server:

```bash
cd frontend
npm install
npm start
```

`npm start` is configured to pass `--ssl` automatically, so Angular serves over HTTPS at **`https://localhost:4200`**.

- The first time you open `https://localhost:4200` (and when it calls `https://localhost:7230`), accept the local dev certificate warning in your browser if prompted.
- Make sure `https://localhost:4200` is included in your CORS policy in `backend/NoteWithAKey.Api/Program.cs`.

## Deployment Overview

### Backend (MonsterASP.NET)
1. Publish a release build:
   ```bash
   cd backend/NoteWithAKey.Api
   dotnet publish -c Release -o ./publish
   ```
2. Zip the **contents** inside `publish/` (not the folder itself) and upload/unzip them into `/wwwroot` via MonsterASP File Manager (checking *Overwrite existing files* and *Restart application pool before extracting*).
3. Add your secret pepper and internal PostgreSQL connection string inside `<aspNetCore>` in `/wwwroot/web.config`:
   ```xml
   <environmentVariables>
     <environmentVariable name="Security__Pepper" value="<your-long-random-secret>" />
     <environmentVariable name="ConnectionStrings__DefaultConnection" value="Host=dbXXXX.databaseasp.net;Port=5432;Database=YOUR_DB;Username=YOUR_USER;Password=YOUR_PASS;SSL Mode=Prefer;" />
   </environmentVariables>
   ```
   *(Use the internal host without `.public.` inside `web.config`, and make sure `<aspNetCore ... hostingModel="inprocess">` is not self-closing with `/>`.)*
4. Ensure your GitHub Pages origin (`https://29lisek92.github.io` — no repo path or trailing slash) is allowed in CORS.

### Frontend (GitHub Pages)
1. Set `frontend/src/environments/environment.ts` to your live API URL (`https://notewithakey.doasp.net/api/text`).
2. Deploy from the `frontend/` folder to the `gh-pages` branch:
   ```bash
   cd frontend
   npx ng deploy --base-href=/NoteWithAKey/
   ```
3. In GitHub → **Settings → Pages**, serve from the `gh-pages` branch (`/ (root)`).

## Roadmap

- [x] Note creation & retrieval (`POST` only, keys never in the URL)
- [x] HMAC-SHA256 key hashing with a server-side secret pepper
- [x] Per-IP rate limiting & payload validation
- [x] Automatic 24-hour background note cleanup
- [x] Global exception handling
- [x] Local HTTPS development setup (`dotnet dev-certs` + `npm start --ssl`)
- [x] Live deployment (GitHub Pages + MonsterASP.NET with HTTPS)
- [x] Database persistence (Entity Framework Core + PostgreSQL)
