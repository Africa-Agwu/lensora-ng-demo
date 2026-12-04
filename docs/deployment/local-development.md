# Local Development Guide

## Prerequisites

Ensure you have the following installed on your development workstation:
- **.NET 10 SDK** (v10.0.100 or higher)
- **Node.js** (v20+ or v22+ LTS) and **npm**
- **Docker & Docker Compose** (optional for local SQLite testing, required for full PostgreSQL + MinIO stack)
- **Git**

---

## 1. Environment Setup

Copy the example environment configuration into the project root:

```bash
cp .env.example .env
```

Review `.env` to customize local ports, credentials, or feature flags if needed.

---

## 2. Infrastructure Services (Docker)

To launch PostgreSQL 17 and MinIO object storage:

```bash
docker compose up -d
```

Verify that services are running and healthy:
- **PostgreSQL**: `localhost:5432` (database: `lensora_dev`, user: `lensora`, pass: `lensora_dev_password`)
- **MinIO Console**: `http://localhost:9001` (user: `lensora_minio_root`, pass: `lensora_minio_password`)
- **MinIO S3 API**: `http://localhost:9000`

---

## 3. Backend API (.NET 10)

The backend is built with ASP.NET Core 10, Wolverine, and EF Core 10.

### Restore & Build
```bash
dotnet restore backend/Lensora.slnx
dotnet build backend/Lensora.slnx
```

### Run Unit and Integration Tests
```bash
dotnet test backend/Lensora.slnx
```

### Run the API Server
```bash
dotnet run --project backend/src/Lensora.Api/Lensora.Api.csproj
```
The API listens on `http://127.0.0.1:3001` with OpenAPI documentation accessible at `http://127.0.0.1:3001/openapi/v1.json` or Swagger UI at `http://127.0.0.1:3001/swagger`.

Health endpoints:
- Liveness: `http://127.0.0.1:3001/health/live`
- Readiness: `http://127.0.0.1:3001/health/ready`
- System Status: `http://127.0.0.1:3001/api/health`

---

## 4. Frontend Application (React 19 + TypeScript + Vite)

The frontend is an interactive creative marketplace and studio management application.

### Install Dependencies
```bash
npm install
```

### Start Development Server
```bash
npm run dev
```
Vite runs on `http://localhost:5173` and automatically proxies all `/api/*` requests to the .NET API at `http://127.0.0.1:3001`.

### Build Frontend
```bash
npm run build
```

---

## 5. Fast In-Memory Testing Mode

For rapid developer iteration without starting Docker:
- Set `DatabaseProvider=Sqlite` in `backend/src/Lensora.Api/appsettings.Development.json` or via environment variable.
- The system will automatically use SQLite in-memory or local file mode.
- Integration test suites run completely self-contained in memory without external dependencies.
