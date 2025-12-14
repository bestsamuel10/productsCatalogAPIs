# Changelog

All notable changes to this project will be documented in this file.  
This project adheres to [Semantic Versioning](https://semver.org/).

---

## [1.0.0] - 2025-01-01
### Added
- Initial release of ProductCatalog API
- Clean Architecture structure (Domain, Application, Infrastructure, Api)
- CRUD endpoints for Products, Categories, and Orders
- EF Core with SQL Server
- JWT Authentication & Authorization
- Validation with FluentValidation
- Logging with Serilog
- Swagger/OpenAPI documentation
- Unit & Integration tests
- CI/CD pipeline with GitHub Actions
- Docker support

---

## [1.1.0] - 2025-02-15
### Added
- API Versioning support
- Health checks (`/health`) endpoint
- Prometheus metrics (`/metrics`) endpoint
- OpenTelemetry tracing

### Changed
- Improved repository queries with `AsNoTracking()`
- Added pagination support for product queries

---

## [1.2.0] - 2025-03-20
### Added
- Redis caching layer for products
- Background job processing with Hangfire
- Indexes on `Product.Name` and `Product.Sku.Code`

### Fixed
- Bug in order placement when multiple items share the same product ID

---

## [Unreleased]
### Planned
- GraphQL support for flexible queries
- API Gateway integration for rate limiting
- Kubernetes deployment manifests
- Monitoring dashboards with Grafana + Prometheus
