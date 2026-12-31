# NoteWithAKey!

A lightweight full-stack web application for saving and retrieving temporary text notes protected by a randomly generated 20-character key.

> **Status:** Live MVP using in-memory storage — notes are cleared when the server restarts, sleeps, or redeploys. Database persistence with Entity Framework Core is planned next.

## Live Demo

- **Frontend (GitHub Pages):** `https://YOUR-USERNAME.github.io/YOUR-REPO-NAME/` *(replace with your real link)*
- **Backend API (MonsterASP.NET):** `https://notewithakey.doasp.net`

## Features

- **Cryptographic Key Generation:** Generates a 20-character access key using `RandomNumberGenerator.GetString`.
- **Peppered Key Hashing:** Keys are hashed with HMAC-SHA256 using a server-side secret pepper (`Security:Pepper`) before storage.
- **Private Retrieval:** Notes are fetched via `POST /api/text/read` so the key is sent in the request body instead of the URL, with `Cache-Control: no-store` on read responses.
- **24-Hour Expiration:** Notes automatically expire and are removed after 24 hours by a background worker (`BackgroundService` + `PeriodicTimer`).
- **API Protection:**
  - Per-IP rate limiting (`FixedWindowRateLimiter` – 10 requests per minute, returns `429 Too Many Requests`).
  - Payload validation (`5000` character maximum note length).
  - Global exception handling (`IExceptionHandler`) that returns safe error responses without leaking internal details.
- **Frontend UX:**
  - One-click clipboard copy for generated keys (using the HTTPS-only Clipboard API).
  - Client-side validation for empty notes/keys and clear feedback for `400`, `404`, and `429` responses.
  - Dark / light theme toggle.

## Tech Stack

- **Backend:** C#, ASP.NET Core Web API (.NET), Scalar (OpenAPI)
- **Frontend:** Angular, TypeScript, SCSS
- **Hosting:** MonsterASP.NET (API with HTTPS) & GitHub Pages (frontend)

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

The API requires a secret pepper (`Security:Pepper`) for HMAC-SHA256 hashing and will throw an error without it. Store it locally with .NET User Secrets so it is never committed to Git:

```bash
cd backend
dotnet user-secrets init
dotnet user-secrets set "Security:Pepper" "<your-long-random-secret>"
dotnet run
```

By default, the API runs at `https://localhost:7230` (with Scalar API docs available at `https://localhost:7230/scalar/v1` in Development).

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
- Make sure `https://localhost:4200` is included in your CORS policy in `backend/Program.cs`.

## Deployment Overview

### Backend (MonsterASP.NET)
1. Publish a release build:
   ```bash
   cd backend
   dotnet publish -c Release -o ./publish
   ```
2. Zip the **contents** inside `publish/` (not the folder itself) and upload/unzip them into `/wwwroot` via MonsterASP File Manager.
3. Add your secret pepper inside `<aspNetCore>` in `/wwwroot/web.config`:
   ```xml
   <environmentVariables>
     <environmentVariable name="Security__Pepper" value="<your-long-random-secret>" />
   </environmentVariables>
   ```
4. Ensure your GitHub Pages origin (`https://YOUR-USERNAME.github.io` — no repo path or trailing slash) is allowed in CORS.

### Frontend (GitHub Pages)
1. Set `frontend/src/environments/environment.ts` to your live API URL (`https://notewithakey.doasp.net/api/text`).
2. Deploy from the `frontend/` folder to the `gh-pages` branch:
   ```bash
   cd frontend
   npx ng deploy --base-href=/YOUR-REPO-NAME/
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
- [ ] Database persistence (Entity Framework Core)
