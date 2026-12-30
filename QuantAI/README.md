# QuantAI – Foundation v1

Modular algorithmic-trading platform foundation for Windows 10.

## Prerequisites
- Windows 10
- .NET 10 SDK
- Python 3.12 (existing installation) and pip
- Docker Desktop with WSL2 backend
- Git

## Infrastructure
Copy `.env.example` to `.env`, change `DB_PASSWORD`, then:

```powershell
Copy-Item .env.example .env
docker compose up -d
docker compose ps
```

PostgreSQL/TimescaleDB: `127.0.0.1:5432`, database/user `quantai`.
Redis: `127.0.0.1:6379`.

## .NET API
```powershell
cd backend
dotnet restore
$env:ConnectionStrings__QuantAI = "Host=127.0.0.1;Port=5432;Database=quantai;Username=quantai;Password=<DB_PASSWORD>"
dotnet ef database update --project src/QuantAI.Infrastructure --startup-project src/QuantAI.Api
dotnet run --project src/QuantAI.Api
```
Replace `<DB_PASSWORD>` with the same value configured in `.env`. The API reads its PostgreSQL connection from the `ConnectionStrings__QuantAI` environment variable.

Liveness: `http://localhost:5050/api/health` (API process). Readiness: `http://localhost:5050/api/health/ready` (PostgreSQL connection). Scalar/OpenAPI are enabled in Development.

## Python AI Engine
```powershell
cd services/ai-engine
python --version
python -m venv .venv
.\.venv\Scripts\Activate.ps1
python -m pip install --upgrade pip
python -m pip install -r requirements.txt
python -m uvicorn app.main:app --reload --host 127.0.0.1 --port 8000
```
Health: `http://127.0.0.1:8000/health`; docs: `/docs`.

## Tests
```powershell
cd backend
dotnet test
cd ..\services\ai-engine
python -m pytest
```

Foundation only: no market predictions, order placement or live trading.
