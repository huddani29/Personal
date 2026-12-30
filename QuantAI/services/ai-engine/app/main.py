from datetime import datetime, timezone
from fastapi import FastAPI

app = FastAPI(title="QuantAI AI Engine", version="1.0.0")


@app.get("/health", tags=["System"])
async def health() -> dict[str, str]:
    return {
        "service": "QuantAI AI Engine",
        "status": "healthy",
        "timestamp": datetime.now(timezone.utc).isoformat(),
    }


@app.get("/api/v1/market/status", tags=["Market"])
async def market_status() -> dict[str, object]:
    return {
        "status": "initializing",
        "connected_broker": None,
        "active_models": [],
    }
