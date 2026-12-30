# NoteWithAKey!

A lightweight full-stack web application for saving and retrieving temporary text notes protected by a randomly generated 20-character key.

> **Status:** Work in progress (MVP with in-memory storage). Database persistence and SHA-256 key hashing are planned next.

## Features

- **Cryptographic Key Generation:** Automatically generates a 20-character access key using `RandomNumberGenerator`.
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
```bash
cd backend
dotnet run
```
The API starts locally (e.g., at `http://localhost:5161`).

### 2. Run the Frontend
```bash
cd frontend
npm install
npm start
```
Open `http://localhost:4200` in your browser.

## Roadmap

- [x] Basic note creation & retrieval (`POST` / `GET`)
- [x] Per-IP rate limiting & payload validation
- [x] Automatic 24-hour note cleanup in the background
- [ ] Database persistence (Entity Framework Core)
- [ ] SHA-256 key hashing before storage
