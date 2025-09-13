#!/bin/bash

# ADOTTA Backend Development Setup Script
# This script sets up the development environment

set -e

echo "🛠️  Setting up ADOTTA Backend Development Environment..."

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

print_status() {
    echo -e "${GREEN}[INFO]${NC} $1"
}

print_warning() {
    echo -e "${YELLOW}[WARNING]${NC} $1"
}

print_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

print_step() {
    echo -e "${BLUE}[STEP]${NC} $1"
}

# Check prerequisites
print_step "Checking prerequisites..."

# Check if .NET 8 SDK is installed
if ! dotnet --version | grep -q "8\."; then
    print_error ".NET 8 SDK is not installed. Please install .NET 8 SDK."
    exit 1
fi
print_status "✅ .NET 8 SDK is installed"

# Check if Docker is running
if ! docker info > /dev/null 2>&1; then
    print_error "Docker is not running. Please start Docker."
    exit 1
fi
print_status "✅ Docker is running"

# Restore packages
print_step "Restoring NuGet packages..."
dotnet restore
print_status "✅ Packages restored"

# Build solution
print_step "Building solution..."
dotnet build
print_status "✅ Solution built successfully"

# Start development services
print_step "Starting development services..."
docker-compose -f docker-compose.dev.yml up -d

# Wait for services
print_status "Waiting for services to start..."
sleep 20

# Run database migrations
print_step "Running database migrations..."
dotnet ef database update --project ADOTTA.Backend.Infrastructure/ADOTTA.Backend.Infrastructure --startup-project ADOTTA.Backend.API/ADOTTA.Backend.API
print_status "✅ Database migrations applied"

print_status "🎉 Development environment is ready!"
print_status "API is available at: http://localhost:8080"
print_status "Swagger documentation: http://localhost:8080/swagger"
print_status "Database: localhost:1434 (sa/DevPassword123!)"
print_status "Redis: localhost:6380"

print_warning "To start the API in development mode with hot reload:"
print_warning "dotnet watch run --project ADOTTA.Backend.API/ADOTTA.Backend.API"
