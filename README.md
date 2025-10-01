# Order Management System API

## Overview

The Order Service is a microservice for a logistic application to manage product, creates orders, and retrieves basic real-time reports.

## Prerequisites

- .NET SDK 8.0+
- Visual Studio 2022 (v17.8+) with ASP.NET and web development workload

Verify installation:
```
dotnet --version
```

## Getting Started

### Run with Visual Studio
1. Open the solution in Visual Studio.
2. Set the API project as the Startup Project.
3. Select the **http** or **https** profile.
4. Press F5 to run with the debugger.

### Run with .NET CLI
1. Restore packages:
   ```
   dotnet restore
   ```
2. Build:
   ```
   dotnet build
   ```
3. Run (from the API project directory that contains the `.csproj`):
   ```
   dotnet run
   ```
- The API listens on:
  - HTTP: http://localhost:5100
  - HTTPS: https://localhost:7077
  - Or default Kestrel ports 5000/5001 depending on configuration.
- If OpenAPI/Swagger is enabled for Development, navigate to `/swagger`.

## Configuration

Configuration is loaded from `appsettings.json`, `appsettings.{Environment}.json`, environment variables, and command-line arguments.

Common settings:
- `ASPNETCORE_ENVIRONMENT` (e.g., Development, Staging, Production)
- `ASPNETCORE_URLS` (e.g., `http://+:8080`)
- Connection strings via `ConnectionStrings__Default`

Example `appsettings.json` snippet:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.Hosting.Lifetime": "Information"
    }
  },
  "AllowedHosts": "*"
}
```

Override via environment variables (examples):
- `ConnectionStrings__Default=Server=localhost;Database=orders;User Id=sa;Password=Your_password123;TrustServerCertificate=True;`
- `Logging__LogLevel__Default=Debug`

## Run with Docker (optional)

Build image (from the repository root if `Dockerfile` exists there):
```
docker build -t order-management-api .
```

Run container:
```
docker run -p 8080:80 -p 8443:443 --name order-management-api order-management-api
```

Pass configuration at runtime:
```
docker run -e "ASPNETCORE_ENVIRONMENT=Production" -p 8080:80 -p 8443:443 --name order-management-api order-management-api
```

## Tests

- Run all tests:
  - In Visual Studio: open Test Explorer, click Run All.
  - Or via .NET CLI:
    ```
    dotnet test
    ```


## Troubleshooting

- Ports already in use: change `ASPNETCORE_URLS` or stop conflicting processes.
- Swagger not visible: ensure `ASPNETCORE_ENVIRONMENT=Development` and Swagger is enabled in `Program.cs`.
- SSL issues locally: run `dotnet dev-certs https --trust`.
