#!/bin/bash

# ADOTTA Backend Deployment Script
# This script handles the deployment of the ADOTTA Backend API

set -e

echo "🚀 Starting ADOTTA Backend Deployment..."

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Function to print colored output
print_status() {
    echo -e "${GREEN}[INFO]${NC} $1"
}

print_warning() {
    echo -e "${YELLOW}[WARNING]${NC} $1"
}

print_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

# Check if Docker is running
if ! docker info > /dev/null 2>&1; then
    print_error "Docker is not running. Please start Docker and try again."
    exit 1
fi

# Check if docker-compose is available
if ! command -v docker-compose &> /dev/null; then
    print_error "docker-compose is not installed. Please install docker-compose and try again."
    exit 1
fi

# Environment selection
ENVIRONMENT=${1:-production}

print_status "Deploying for environment: $ENVIRONMENT"

# Stop existing containers
print_status "Stopping existing containers..."
docker-compose down

# Remove old images (optional)
if [ "$2" = "--clean" ]; then
    print_warning "Cleaning up old images..."
    docker-compose down --rmi all
fi

# Build and start services
print_status "Building and starting services..."
if [ "$ENVIRONMENT" = "development" ]; then
    docker-compose -f docker-compose.dev.yml up --build -d
else
    docker-compose up --build -d
fi

# Wait for services to be ready
print_status "Waiting for services to be ready..."
sleep 30

# Check service health
print_status "Checking service health..."

# Check API health
if curl -f http://localhost:8080/health > /dev/null 2>&1; then
    print_status "✅ API is healthy"
else
    print_warning "⚠️  API health check failed"
fi

# Check database connection
if docker-compose exec -T sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourStrong@Passw0rd -Q "SELECT 1" > /dev/null 2>&1; then
    print_status "✅ Database is accessible"
else
    print_warning "⚠️  Database connection check failed"
fi

# Check Redis connection
if docker-compose exec -T redis redis-cli ping > /dev/null 2>&1; then
    print_status "✅ Redis is accessible"
else
    print_warning "⚠️  Redis connection check failed"
fi

print_status "🎉 Deployment completed successfully!"
print_status "API is available at: http://localhost:8080"
print_status "Swagger documentation: http://localhost:8080/swagger"

# Show running containers
print_status "Running containers:"
docker-compose ps
