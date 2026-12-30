# BioTablero CM

Backend for BioTablero's Community Monitoring module.

Built with .NET 10.0.

## Requirements

* [.NET 10.0 (SDK)](https://dotnet.microsoft.com/en-us/download)
* [dependent services](#dependent-services)

## Dependent Services

This project relies on the following external services. Ensure they are running and reachable with the configuration defined in `.env` before starting the application or running migrations.

- `PostgreSQL` with `PostGIS`
- `S3 Bucket` (`LocalStack` for local environments)
- `Keycloak` (For user management and authentication)
- `SMTP Server` (`MailHog` for local environments)

## Getting Started

### Environment Variables

Generate a `.env` file with the project parameters. You can generate the file based on the `sample.env` example.

### Install dependencies

```sh
# Install EF Core tools
dotnet tool install --global dotnet-ef --version 10.0.11
# Install project dependencies
dotnet restore
```

> **Note:** After installing `dotnet-ef`, verify that the command works and is correctly configured in the `PATH` variable.

### Run database migrations

```sh
dotnet ef database update --startup-project src/WebApi --project src/Infrastructure --context GeneralContext
```

### Run development server

```sh
dotnet run --environment Development --project src/WebApi/WebApi.csproj
```

Check OpenAPI docs [here](http://localhost:8001/scalar).

## Code checks

### dotnet-format

Formats code to match `.editorconfig` settings.

```sh
# Check format
dotnet format --verify-no-changes
# Fix format issues
dotnet format
```

### Warnings

Check project warnings as errors

```sh
dotnet build --no-incremental -warnaserror
```

## Database migrations

> Check the format of the generated code before uploading it to the repository

> Replace the `MIGRATION_NAME` variable with a short description in **Pascal Case**

```sh
# List all migrations
dotnet ef migrations list --startup-project src/WebApi --project src/Infrastructure --context GeneralContext
# Generate migration
dotnet ef migrations add $MIGRATION_NAME --startup-project src/WebApi --project src/Infrastructure --output-dir Persistence/Migrations --context GeneralContext
# Apply format rules in Infrastructure project (twice)
dotnet format src/Infrastructure && dotnet format src/Infrastructure
```

If you need to remove the last generated migration, you can do so with the command: `dotnet ef migrations remove --startup-project src/WebApi --project src/Infrastructure --context GeneralContext`.

## Docker

### Build image

```sh
# Build image
docker build -t biotablero-cm-backend:latest-dev .
# Run temporal container for development environment
docker run -it --rm --env-file .env -e ASPNETCORE_ENVIRONMENT=Development --name bt-cm-backend -p 8001:8080 --network=cm-local_bt-search-network biotablero-cm-backend:latest-dev
```