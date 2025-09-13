# 🐳 ADOTTA Backend - Docker Configuration

This document describes the Docker configuration for the ADOTTA Backend API.

## 📋 Prerequisites

- Docker Desktop installed and running
- Docker Compose v3.8 or higher
- .NET 8 SDK (for development)

## 🚀 Quick Start

### Production Environment

```bash
# Start all services
docker-compose up -d

# Or use the deployment script
./scripts/deploy.sh production
```

### Development Environment

```bash
# Start development services
docker-compose -f docker-compose.dev.yml up -d

# Or use the development setup script
./scripts/dev-setup.sh
```

## 🏗️ Architecture

The Docker setup includes the following services:

### Core Services
- **adotta-api**: The main API service (.NET 8)
- **sqlserver**: SQL Server 2022 database
- **redis**: Redis cache server
- **nginx**: Reverse proxy and load balancer

### Network
- **adotta-network**: Bridge network for service communication

## 📁 File Structure

```
├── docker-compose.yml          # Production configuration
├── docker-compose.dev.yml      # Development configuration
├── .dockerignore               # Docker build ignore file
├── ADOTTA.Backend.API/
│   ├── Dockerfile              # Production Dockerfile
│   └── Dockerfile.dev           # Development Dockerfile
├── nginx/
│   └── nginx.conf              # Nginx configuration
└── scripts/
    ├── deploy.sh               # Deployment script
    ├── dev-setup.sh            # Development setup script
    ├── init-db.sql             # Database initialization
    └── init-db-dev.sql         # Development database initialization
```

## 🔧 Configuration

### Environment Variables

#### Production
- `ASPNETCORE_ENVIRONMENT=Production`
- `ConnectionStrings__DefaultConnection`: SQL Server connection string
- `ConnectionStrings__Redis`: Redis connection string
- `JWT__SecretKey`: JWT secret key
- `JWT__Issuer`: JWT issuer
- `JWT__Audience`: JWT audience
- `SAP__ServiceLayerUrl`: SAP Service Layer URL
- `SAP__Username`: SAP username
- `SAP__Password`: SAP password
- `SAP__CompanyDB`: SAP company database

#### Development
- `ASPNETCORE_ENVIRONMENT=Development`
- Development-specific connection strings and settings

### Ports

#### Production
- **80**: HTTP (redirects to HTTPS)
- **443**: HTTPS
- **8080**: API (internal)
- **1433**: SQL Server
- **6379**: Redis

#### Development
- **8080**: API
- **1434**: SQL Server
- **6380**: Redis

## 🛠️ Development

### Hot Reload Development

```bash
# Start only database services
docker-compose -f docker-compose.dev.yml up sqlserver-dev redis-dev -d

# Run API with hot reload
dotnet watch run --project ADOTTA.Backend.API/ADOTTA.Backend.API
```

### Database Migrations

```bash
# Add new migration
dotnet ef migrations add MigrationName --project ADOTTA.Backend.Infrastructure/ADOTTA.Backend.Infrastructure --startup-project ADOTTA.Backend.API/ADOTTA.Backend.API

# Update database
dotnet ef database update --project ADOTTA.Backend.Infrastructure/ADOTTA.Backend.Infrastructure --startup-project ADOTTA.Backend.API/ADOTTA.Backend.API
```

## 🔍 Monitoring and Health Checks

### Health Endpoints
- **API Health**: `http://localhost:8080/health`
- **Swagger Documentation**: `http://localhost:8080/swagger` (available in both Development and Production)

### Service Health Checks
All services include health checks that verify:
- API responsiveness
- Database connectivity
- Redis connectivity

## 🚀 Deployment

### Production Deployment

```bash
# Deploy with clean build
./scripts/deploy.sh production --clean

# Deploy without cleaning
./scripts/deploy.sh production
```

### Development Deployment

```bash
# Setup development environment
./scripts/dev-setup.sh
```

## 🐛 Troubleshooting

### Common Issues

1. **Port Conflicts**
   ```bash
   # Check what's using the ports
   netstat -tulpn | grep :8080
   netstat -tulpn | grep :1433
   ```

2. **Database Connection Issues**
   ```bash
   # Check SQL Server logs
   docker-compose logs sqlserver
   
   # Test database connection
   docker-compose exec sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourStrong@Passw0rd -Q "SELECT 1"
   ```

3. **API Not Starting**
   ```bash
   # Check API logs
   docker-compose logs adotta-api
   
   # Check if all dependencies are running
   docker-compose ps
   ```

### Logs

```bash
# View all logs
docker-compose logs

# View specific service logs
docker-compose logs adotta-api
docker-compose logs sqlserver
docker-compose logs redis
docker-compose logs nginx

# Follow logs in real-time
docker-compose logs -f adotta-api
```

## 🔒 Security Considerations

- Change default passwords in production
- Use environment variables for sensitive data
- Enable HTTPS in production
- Configure firewall rules
- Regular security updates

## 📊 Performance

- Nginx reverse proxy for load balancing
- Redis caching for improved performance
- Connection pooling for database
- Health checks for monitoring

## 🧪 Testing

```bash
# Run tests
dotnet test

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"
```
