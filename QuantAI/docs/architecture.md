# QuantAI Architecture – Foundation v1

- ASP.NET Core API: application control plane.
- Python FastAPI: market data and AI processing.
- PostgreSQL with TimescaleDB: relational and time-series persistence.
- Redis: cache and future background-work infrastructure.
- IBKR adapter: isolated broker integration boundary.

Foundation v1 does not place orders. Future order execution must be isolated
from signal generation and protected by an independent risk engine.
