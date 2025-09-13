# Use the official .NET 8 runtime as base image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Use the official .NET 8 SDK for building
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY ["ADOTTA.Backend.API/ADOTTA.Backend.API.csproj", "ADOTTA.Backend.API/"]
COPY ["ADOTTA.Backend.Core/ADOTTA.Backend.Core.csproj", "ADOTTA.Backend.Core/"]
COPY ["ADOTTA.Backend.Infrastructure/ADOTTA.Backend.Infrastructure.csproj", "ADOTTA.Backend.Infrastructure/"]
COPY ["ADOTTA.Backend.Shared/ADOTTA.Backend.Shared.csproj", "ADOTTA.Backend.Shared/"]

# Restore dependencies
RUN dotnet restore "ADOTTA.Backend.API/ADOTTA.Backend.API.csproj"

# Copy all source code
COPY . .

# Build the application
WORKDIR "/src/ADOTTA.Backend.API"
RUN dotnet build "ADOTTA.Backend.API.csproj" -c Release -o /app/build

# Publish the application
FROM build AS publish
RUN dotnet publish "ADOTTA.Backend.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final stage/image
FROM base AS final
WORKDIR /app

# Create logs directory
RUN mkdir -p /app/logs

# Copy published application
COPY --from=publish /app/publish .

# Set environment variables
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080

# Create non-root user for security
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser

ENTRYPOINT ["dotnet", "ADOTTA.Backend.API.dll"]
