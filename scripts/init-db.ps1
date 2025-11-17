#Requires -Version 5.0
<#
.SYNOPSIS
    Initialize the Task Board database for local development.

.DESCRIPTION
    This script creates a PostgreSQL container, applies EF Core migrations,
    and seeds initial data for local development.

.PARAMETER PostgresPassword
    The password for the PostgreSQL admin user. Defaults to 'postgres'.

.PARAMETER PostgresPort
    The port to expose PostgreSQL on. Defaults to 5432.

.PARAMETER DatabaseName
    The database name to create. Defaults to 'taskboard'.

.EXAMPLE
    .\init-db.ps1
    .\init-db.ps1 -PostgresPassword "secure-password" -PostgresPort 5433
#>

param(
  [string]$PostgresPassword = "postgres",
  [int]$PostgresPort = 5432,
  [string]$DatabaseName = "taskboard"
)

$ErrorActionPreference = "Stop"

Write-Host "Initializing Task Board Database..." -ForegroundColor Green

# Check if Docker is available
try {
  $null = docker ps
}
catch {
  Write-Error "Docker is not running or not installed. Please start Docker and try again."
  exit 1
}

# Define container name
$ContainerName = "taskboard-postgres-dev"

# Stop and remove existing container if it exists
Write-Host "Checking for existing container..." -ForegroundColor Yellow
$existingContainer = docker ps -a --filter "name=$ContainerName" --quiet
if ($existingContainer) {
  Write-Host "Stopping and removing existing container..." -ForegroundColor Yellow
  docker stop $ContainerName -ErrorAction SilentlyContinue
  docker rm $ContainerName -ErrorAction SilentlyContinue
  Start-Sleep -Seconds 2
}

# Start PostgreSQL container
Write-Host "Starting PostgreSQL container..." -ForegroundColor Yellow
docker run -d `
  --name $ContainerName `
  -e POSTGRES_PASSWORD=$PostgresPassword `
  -e POSTGRES_DB=$DatabaseName `
  -p "${PostgresPort}:5432" `
  postgres:16-alpine

# Wait for PostgreSQL to be ready
Write-Host "Waiting for PostgreSQL to be ready..." -ForegroundColor Yellow
$maxAttempts = 30
$attempt = 0
while ($attempt -lt $maxAttempts) {
  try {
    $null = docker exec $ContainerName pg_isready -U postgres -h localhost
    if ($?) {
      Write-Host "PostgreSQL is ready!" -ForegroundColor Green
      break
    }
  }
  catch {}
  $attempt++
  Start-Sleep -Seconds 1
}

if ($attempt -eq $maxAttempts) {
  Write-Error "PostgreSQL failed to start after $maxAttempts attempts."
  exit 1
}

# Set environment variable for EF Core
$env:DATABASE_URL = "postgres://postgres:$PostgresPassword@localhost:$PostgresPort/$DatabaseName"

# Apply migrations
Write-Host "Applying EF Core migrations..." -ForegroundColor Yellow
$projectPath = Join-Path $PSScriptRoot ".." "src" "TaskBoard" "TaskBoard.csproj"
dotnet ef database update --project $projectPath

if ($LASTEXITCODE -ne 0) {
  Write-Error "Failed to apply migrations."
  exit 1
}

Write-Host ""
Write-Host "Database initialization complete!" -ForegroundColor Green
Write-Host ""
Write-Host "Connection details:" -ForegroundColor Cyan
Write-Host "  Host: localhost"
Write-Host "  Port: $PostgresPort"
Write-Host "  Database: $DatabaseName"
Write-Host "  Username: postgres"
Write-Host "  Password: $PostgresPassword"
Write-Host ""
Write-Host "Container name: $ContainerName" -ForegroundColor Cyan
Write-Host ""
Write-Host "To stop the container: docker stop $ContainerName" -ForegroundColor Gray
Write-Host "To start the container: docker start $ContainerName" -ForegroundColor Gray
Write-Host "To remove the container: docker rm -f $ContainerName" -ForegroundColor Gray
