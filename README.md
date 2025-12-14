# ProductCatalog API

A production-grade C# Web API for managing products, categories, and orders.  
Built with **Clean Architecture** principles: Domain, Application, Infrastructure, and API layers.

---

##  Features
- CRUD operations for Products, Categories, and Orders
- EF Core with SQL Server
- JWT Authentication & Authorization
- Validation with FluentValidation
- Logging with Serilog
- Swagger/OpenAPI documentation
- Unit & Integration tests
- CI/CD with GitHub Actions
- Docker support

---

##  Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local or Docker)
- Docker (optional, for containerized setup)

---

## Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/your-org/ProductCatalog.git
   cd ProductCatalog




dotnet restore
dotnet ef database update --project ProductCatalog.Infrastructure
dotnet test
docker-compose up --build

dotnet run --project ProductCatalog.Api
http://localhost:5000

POST /api/v1/products
Content-Type: application/json

{
  "name": "Laptop",
  "skuCode": "SKU12345",
  "price": 1200,
  "currency": "USD",
  "categoryId": "guid-here"
}

