# NoteWithAKey!

A lightweight full-stack web application for saving and retrieving temporary text notes protected by a randomly generated 20-character key.

> **Status:** Work in progress (MVP with in-memory storage). Database persistence is planned next.

## Features

- **Cryptographic Key Generation:** Automatically generates a 20-character access key using `RandomNumberGenerator`.
- **Key Hashing:** Keys are hashed with HMAC-SHA256 before storage.
- **Private Retrieval:** Notes are read via `POST /api/text/read`, so the key is sent in the request body instead of the URL.
- **24-Hour Expiration:** Notes automatically expire and are cleaned up after 24 hours via a background worker (`BackgroundService` + `PeriodicTimer`).
- **API Protection:**
  - Per-IP rate limiting (`FixedWindowRateLimiter` – 10 requests per minute).
  - Maximum note length validation (`5000` characters).
- **One-Click Copy:** Instant copying of generated keys to the clipboard.

## Tech Stack

- **Backend:** C#, ASP.NET Core Web API (.NET), Scalar (OpenAPI)
- **Frontend:** Angular, TypeScript, SCSS

## Project Structure

```text
NoteWithAKey/
├── backend/   # ASP.NET Core Web API
└── frontend/  # Angular standalone client
```

## Getting Started

### 1. Run the Backend
The API needs a secret pepper (`Security:Pepper`) for HMAC-SHA256 hashing and will fail without it. For local development, store it with .NET user secrets:

```bash
cd backend
dotnet user-secrets init
dotnet user-secrets set "Security:Pepper" "<your-long-random-secret>"
dotnet run
```
The API starts locally (e.g., at `https://localhost:7230`).

### 2. Run the Frontend
```bash
cd frontend
npm install
npm start
```
Open `https://localhost:4200` in your browser.

## Roadmap

- [x] Basic note creation & retrieval (`POST` only, keys never in the URL)
- [x] Per-IP rate limiting & payload validation
- [x] Automatic 24-hour note cleanup in the background
- [ ] Database persistence (Entity Framework Core)
- [x] HMAC-SHA256 key hashing before storage
