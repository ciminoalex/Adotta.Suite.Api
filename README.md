# ADOTTA Suite API

Un'API Web .NET 8 completa per il sistema di gestione progetti ADOTTA.Suite con integrazione SAP Business One.

## 🚀 Caratteristiche Principali

- **Framework**: .NET 8 Web API
- **Database**: Entity Framework Core con SQL Server
- **Autenticazione**: JWT Bearer Token
- **Documentazione**: Swagger/OpenAPI
- **Logging**: Serilog
- **Validazione**: FluentValidation
- **Mapping**: AutoMapper
- **Caching**: Redis
- **Containerizzazione**: Docker
- **Integrazione SAP**: ServiceLayer e ODBC

## 📋 Funzionalità

### Gestione Progetti
- CRUD completo per progetti
- Gestione stati e progressi
- Relazioni con clienti, team e materiali
- Audit trail completo

### Gestione Clienti
- CRUD completo per clienti
- Ricerca avanzata
- Gestione indirizzi e contatti
- Integrazione con SAP B1

### Gestione Materiali
- Catalogo materiali completo
- Gestione scorte e fornitori
- Controllo scorte minime
- Integrazione con ordini

### Gestione Ordini
- Creazione e gestione ordini
- Tracking stato ordini
- Gestione articoli ordine
- Integrazione SAP B1

### Timesheet
- Registrazione ore lavoro
- Approvazione timesheet
- Reportistica per progetto/utente
- Categorie attività

### Gestione Utenti e Team
- Autenticazione JWT
- Gestione ruoli (Admin, PM, Timesheet)
- Gestione team e membri
- Profili utente

### Integrazione SAP Business One
- Connessione ServiceLayer
- Connessione ODBC HANA
- Sincronizzazione bidirezionale
- Gestione configurazione

## 🏗️ Architettura

```
ADOTTA.Backend/
├── ADOTTA.Backend.API/           # Controllers e configurazione API
├── ADOTTA.Backend.Core/           # Modelli, interfacce, servizi business
├── ADOTTA.Backend.Infrastructure/ # Entity Framework, repository, SAP integration
├── ADOTTA.Backend.Shared/        # DTOs, utilities, costanti
└── ADOTTA.Backend.Tests/         # Unit e integration tests
```

## 🛠️ Tecnologie Utilizzate

- **.NET 8**: Framework principale
- **Entity Framework Core**: ORM per database
- **SQL Server**: Database principale
- **Redis**: Cache distribuita
- **JWT**: Autenticazione token
- **AutoMapper**: Mapping oggetti
- **FluentValidation**: Validazione dati
- **Serilog**: Logging strutturato
- **Swagger**: Documentazione API
- **Docker**: Containerizzazione

## 🚀 Quick Start

### Prerequisiti

- .NET 8 SDK
- SQL Server (o Docker)
- Redis (opzionale)
- SAP Business One (opzionale)

### Installazione

1. **Clona il repository**
   ```bash
   git clone <repository-url>
   cd ADOTTA.Suite.Api
   ```

2. **Configura la connection string**
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=ADOTTA;Trusted_Connection=true;TrustServerCertificate=true;"
     }
   }
   ```

3. **Esegui il progetto**
   ```bash
   dotnet run --project ADOTTA.Backend.API
   ```

4. **Accedi alla documentazione**
   - Swagger UI: `https://localhost:5001`
   - Health Check: `https://localhost:5001/health`

### Con Docker

1. **Avvia i servizi**
   ```bash
   docker-compose up -d
   ```

2. **Accedi all'API**
   - API: `http://localhost:5000`
   - Swagger: `http://localhost:5000`

## 📚 Documentazione API

### Autenticazione

```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "password123"
}
```

### Progetti

```http
GET /api/projects?pageNumber=1&pageSize=20&searchTerm=progetto
Authorization: Bearer <token>

POST /api/projects
Authorization: Bearer <token>
Content-Type: application/json

{
  "commessaNumber": "PRJ-001",
  "name": "Progetto Test",
  "customerId": 1,
  "installationStartDate": "2024-01-01",
  "installationEndDate": "2024-12-31",
  "linearFootQuantity": 100,
  "squareMetersQuantity": 50,
  "progressPercentage": 0
}
```

### Clienti

```http
GET /api/customers
Authorization: Bearer <token>

POST /api/customers
Authorization: Bearer <token>
Content-Type: application/json

{
  "name": "Cliente Test",
  "email": "cliente@example.com",
  "phone": "+39 123 456 7890"
}
```

### Integrazione SAP B1

```http
GET /api/sapb1/test-connection
Authorization: Bearer <token>

POST /api/sapb1/sync/customers
Authorization: Bearer <token>
```

## 🔧 Configurazione

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ADOTTA;Trusted_Connection=true;TrustServerCertificate=true;",
    "SAPHANA": "Driver={HDBODBC};ServerNode=localhost:30015;DatabaseName=HDB;UID=SYSTEM;PWD=password;"
  },
  "SAPB1": {
    "BaseUrl": "http://localhost:50000/b1s/v1",
    "CompanyDB": "DEV_COMPANY",
    "Username": "manager",
    "Password": "1234",
    "UseServiceLayer": true,
    "UseODBC": false
  },
  "JWT": {
    "SecretKey": "your-secret-key-here-must-be-at-least-32-characters-long",
    "Issuer": "ADOTTA.API",
    "Audience": "ADOTTA.Client",
    "ExpirationMinutes": 60
  },
  "Redis": {
    "ConnectionString": "localhost:6379",
    "Database": 0
  }
}
```

## 🧪 Testing

```bash
# Esegui tutti i test
dotnet test

# Esegui test con coverage
dotnet test --collect:"XPlat Code Coverage"

# Esegui test specifici
dotnet test --filter "Category=Unit"
```

## 📦 Deployment

### Docker

```bash
# Build dell'immagine
docker build -t adotta-api .

# Esegui il container
docker run -p 5000:80 adotta-api
```

### Docker Compose

```bash
# Avvia tutti i servizi
docker-compose up -d

# Visualizza i log
docker-compose logs -f adotta-api

# Ferma i servizi
docker-compose down
```

## 🔒 Sicurezza

- Autenticazione JWT con refresh token
- Validazione input con FluentValidation
- Sanitizzazione dati
- HTTPS enforcement
- CORS configurato
- Logging di sicurezza

## 📊 Monitoring

- Health checks integrati
- Logging strutturato con Serilog
- Metriche di performance
- Audit trail completo

## 🤝 Contribuire

1. Fork del repository
2. Crea un branch per la feature (`git checkout -b feature/AmazingFeature`)
3. Commit delle modifiche (`git commit -m 'Add some AmazingFeature'`)
4. Push al branch (`git push origin feature/AmazingFeature`)
5. Apri una Pull Request

## 📄 Licenza

Questo progetto è sotto licenza MIT. Vedi il file `LICENSE` per i dettagli.

## 📞 Supporto

Per supporto e domande:
- Email: support@adotta.com
- Documentazione: [Wiki del progetto]
- Issues: [GitHub Issues]

## 🗺️ Roadmap

- [ ] Implementazione completa dei test
- [ ] Integrazione con sistemi di notifica
- [ ] Dashboard analytics
- [ ] Mobile API
- [ ] Integrazione con altri ERP
- [ ] Machine Learning per predizioni
