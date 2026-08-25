# HR AI Bot

ASP.NET Core API + Angular frontend. HR asks a question; the app retrieves answers from uploaded documents using local **Ollama** (free).

## Structure

```
hr-ai-bot/
  backend/
    HrAiBot.sln
    HrAiBot.Api/
      Controllers/     # HTTP endpoints
      Services/        # business logic + Ollama
      Repositories/    # database access
      Models/
        Entities/      # EF entities
        Dtos/          # API request/response
      Data/            # AppDbContext (SQL Server)
  frontend/            # Angular 19 UI
  sample-docs/
```

## Flow

`Controller` → `Service` → `Repository` → `SQL Server`

## Prerequisites

1. [.NET 9 SDK](https://dotnet.microsoft.com/download)
2. [Node.js 20+](https://nodejs.org/)
3. [SQL Server](https://www.microsoft.com/sql-server) (Express or full) — default connection uses `WINDOWS-4PGG12B\SQLEXPRESS01`
4. [Ollama](https://ollama.com/download)

```bash
ollama pull llama3.2
ollama pull nomic-embed-text
```

## Run

### Backend

```bash
cd backend
dotnet run --project HrAiBot.Api --launch-profile http
```

API: `http://localhost:5077`  
Database: `HrAiBot` on `WINDOWS-4PGG12B\SQLEXPRESS01` (schema applied on startup via EF migrations)

Connection string is in `backend/HrAiBot.Api/appsettings.json`:

```
Server=WINDOWS-4PGG12B\SQLEXPRESS01;Database=HrAiBot;Trusted_Connection=True;TrustServerCertificate=True;
```

### Migrations

```bash
cd backend
dotnet ef migrations add <Name> --project HrAiBot.Api
dotnet ef database update --project HrAiBot.Api
```

Startup also runs `Database.Migrate()` automatically.

### Frontend

```bash
cd frontend
npm start
```

UI: `http://localhost:4200`

## API

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/health` | Health + model config |
| GET | `/api/documents` | List uploaded docs |
| POST | `/api/documents/upload` | Upload a file |
| DELETE | `/api/documents/{id}` | Remove a doc |
| POST | `/api/chat` | `{ "question": "..." }` |
