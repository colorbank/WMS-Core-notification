# WMS Core - ระบบจัดการคลังสินค้า

ระบบบริหารจัดการคลังสินค้าแบบครบวงจร (Warehouse Management System) สำหรับธุรกิจในการจัดการสินค้า ลายการจัดสินค้า และการติดตามความเคลื่อนไหวของสินค้าในคลัง

## 📋 ข้อมูลโปรเจค

- **ชื่อโปรเจค**: WMS Core Notification
- **Repository**: colorbank/WMS-Core-notification
- **เฟรมเวิร์ก**: .NET 8.0
- **ภาษา**: C#
- **สถาปัตยกรรม**: Clean Architecture (Layered Architecture)

## 🏗️ โครงสร้างโปรเจค

โปรเจคนี้แบ่งออกเป็น 7 module หลัก:

### 1. **01-Framework** (WMS.Framework)
- Module พื้นฐานของระบบ
- ประกอบด้วย utilities, configuration, abstract classes และ interfaces
- รองรับหลายฐานข้อมูล: SQL Server, PostgreSQL, MongoDB
- Dependencies: Entity Framework Core, Dapper, Polly, Health Checks

### 2. **02-Model** (WMS.Model)
- Model, Entity, และ DTO ของระบบ
- Configurations สำหรับ Database
- Folder Structure:
  - `Entities/` - Data Models
  - `DTOs/` - Data Transfer Objects
  - `Configurations/` - Database Configurations

### 3. **03-Business** (WMS.Business)
- Business Logic และ Services
- AutoMapper สำหรับ mapping objects
- FluentValidation สำหรับ validation
- Image processing (SixLabors.ImageSharp)

### 4. **04-Web** (WMS.Web)
- ASP.NET Core Web Application
- Razor Views สำหรับ UI
- Integration กับ Business Logic
- Serilog สำหรับ Logging

### 5. **05-API** (WMS.API)
- RESTful API endpoints
- JWT Authentication
- API Versioning (v1, v2, etc.)
- Swagger/OpenAPI documentation
- Dependencies:
  - Asp.Versioning.Mvc
  - Microsoft.AspNetCore.Authentication.JwtBearer
  - Swashbuckle.AspNetCore

### 6. **Tests** - Unit & Integration Tests
- **WMS.UnitTests** - Unit Tests
- **WMS.IntegrationTests** - Integration Tests

## 🔧 เทคโนโลยีที่ใช้

### Core Framework
- **.NET 8.0** - Runtime Platform
- **C# 12** - Programming Language
- **Entity Framework Core 8.0** - ORM
- **Dapper** - Micro ORM

### Database
- **SQL Server** (Primary)
- **PostgreSQL** (Support)
- **MongoDB** (Support)

### API & Web
- **ASP.NET Core 8.0** - Web Framework
- **Swagger/Swashbuckle** - API Documentation
- **JWT Bearer Authentication** - Security

### Business Logic
- **AutoMapper** - Object Mapping
- **FluentValidation** - Data Validation
- **Polly** - Resilience & Transient-Fault Handling

### Logging & Monitoring
- **Serilog** - Structured Logging
- **Health Checks** - System Health Monitoring

### Image Processing
- **SixLabors.ImageSharp** - Image Processing Library

## 📦 Solution File

### WMS.Enterprise.sln
Solution file หลักที่รวมทุก Projects:

```
WMS.Enterprise.sln
├── 01-Framework
│   └── WMS.Framework
├── 02-Model
│   └── WMS.Model
├── 03-Business
│   └── WMS.Business
├── 04-Web
│   └── WMS.Web
├── 05-API
│   └── WMS.API
└── Tests
    ├── WMS.UnitTests
    └── WMS.IntegrationTests
```

## 🚀 การเริ่มต้นใช้งาน

### ข้อกำหนดเบื้องต้น

- **.NET 8.0 SDK** หรือสูงกว่า
- **Visual Studio 2022** (แนะนำ) หรือ Visual Studio Code
- **SQL Server** หรือ **PostgreSQL** (สำหรับ Database)
- **Git**

### Installation

1. **Clone Repository**
   ```bash
   git clone https://github.com/colorbank/WMS-Core-notification.git
   cd WMS_CORE
   ```

2. **Restore Dependencies**
   ```bash
   dotnet restore
   ```

3. **Build Solution**
   ```bash
   dotnet build
   ```

4. **Update Database** (หากใช้ Entity Framework Migrations)
   ```bash
   cd WMS.Core
   dotnet ef database update --startup-project ../05-API/WMS.API/WMS.API.csproj
   ```

### Running the Application

#### Web Application
```bash
cd WMS.Core/04-Web/WMS.Web
dotnet run
```
เปิด browser ไปที่: `https://localhost:<port>`

#### API Server
```bash
cd WMS.Core/05-API/WMS.API
dotnet run
```
- API Base URL: `https://localhost:<port>/api`
- Swagger UI: `https://localhost:<port>/swagger`

### Running Tests

#### Unit Tests
```bash
cd WMS.Core/Tests/WMS.UnitTests
dotnet test
```

#### Integration Tests
```bash
cd WMS.Core/Tests/WMS.IntegrationTests
dotnet test
```

#### All Tests
```bash
dotnet test
```

## 📁 Project Dependencies

### Dependency Graph
```
WMS.Framework
    ├── Base Infrastructure
    └── Configuration Management

WMS.Model
    └── → WMS.Framework

WMS.Business
    ├── → WMS.Framework
    └── → WMS.Model

WMS.Web
    ├── → WMS.Framework
    ├── → WMS.Model
    └── → WMS.Business

WMS.API
    ├── → WMS.Framework
    ├── → WMS.Model
    └── → WMS.Business

Tests
    ├── → WMS.UnitTests
    └── → WMS.IntegrationTests
```

## ⚙️ Configuration

### appsettings.json Structure
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "...",
    "MongoDbConnection": "..."
  },
  "Logging": {
    "LogLevel": {...}
  },
  "Serilog": {...},
  "Jwt": {
    "Secret": "...",
    "Issuer": "...",
    "Audience": "..."
  }
}
```

### Environment Variables
- `ASPNETCORE_ENVIRONMENT` - Development/Production/Staging
- `ConnectionString` - Database Connection String
- `JWT_SECRET` - JWT Secret Key

## 📝 API Documentation

API documentation สามารถดูได้ที่ Swagger UI หลังจาก run API:

```
https://localhost:<port>/swagger
```

### API Versioning
- ใช้ Query Parameter: `/api/v1/...`, `/api/v2/...`
- หรือ Header: `Accept: application/vnd.api+json;version=1.0`

## 🔐 Authentication

ระบบใช้ **JWT (JSON Web Tokens)** สำหรับการยืนยันตัวตน

### Login Flow
```
POST /api/v1/auth/login
Content-Type: application/json

{
  "username": "user@example.com",
  "password": "password"
}

Response:
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "expiresIn": 3600
}
```

### Using Token
```
GET /api/v1/products
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
```

## 📊 Database

### Supported Databases
1. **SQL Server** (Default)
   - Connection: `Server=.;Database=WMS_Core;Trusted_Connection=true;`

2. **PostgreSQL**
   - Connection: `Host=localhost;Database=wms_core;Username=postgres;Password=...`

3. **MongoDB**
   - Connection: `mongodb://localhost:27017/wms_core`

### Migrations
```bash
# Add new migration
dotnet ef migrations add MigrationName

# Remove last migration
dotnet ef migrations remove

# Update database
dotnet ef database update
```

## 🧪 Testing

### Unit Testing
- Framework: xUnit/NUnit
- Mocking: Moq/NSubstitute

### Integration Testing
- Real database connection
- End-to-end workflow testing

### Running with Coverage
```bash
dotnet test /p:CollectCoverage=true /p:CoverageFormat=opencover
```

## 📚 Project Structure Best Practices

### Naming Conventions
- **Classes**: PascalCase (e.g., `ProductService`)
- **Methods**: PascalCase (e.g., `GetProduct()`)
- **Properties**: PascalCase (e.g., `ProductName`)
- **Private Fields**: camelCase with underscore (e.g., `_logger`)
- **Constants**: UPPER_SNAKE_CASE (e.g., `DEFAULT_PAGE_SIZE`)

### Code Organization
- One class per file (with exceptions for small related classes)
- Logical folder structure matching functionality
- Separation of concerns (SRP - Single Responsibility Principle)

## 🔄 CI/CD Pipeline

ระบบมี GitHub Actions workflows สำหรับ:
- Build & Test
- Code Quality Checks
- Deployment (สำหรับ Production)

## 📖 Documentation

- **API Docs**: Swagger UI ที่ `/swagger`
- **Code Documentation**: XML Comments ใน Source Code
- **Architecture**: Clean Architecture Pattern

## 🤝 Contribution Guide

1. Create a feature branch: `git checkout -b feature/feature-name`
2. Make your changes
3. Write/Update tests
4. Commit with clear messages: `git commit -m "feat: add new feature"`
5. Push to branch: `git push origin feature/feature-name`
6. Create Pull Request

## 📝 Commit Message Convention

```
<type>(<scope>): <subject>

<body>

<footer>
```

### Types
- `feat`: New feature
- `fix`: Bug fix
- `docs`: Documentation changes
- `style`: Code style changes
- `refactor`: Code refactoring
- `test`: Test additions/updates
- `chore`: Build, dependency updates

### Example
```
feat(product): add product search functionality

- Implement search by name, category, and price range
- Add pagination support
- Update product repository with search methods

Closes #123
```

## 🐛 Known Issues

(เพิ่มปัญหาที่ทราบแล้ว หากมี)

## 🚧 Future Enhancements

- [ ] Real-time notifications using SignalR
- [ ] Advanced reporting and analytics
- [ ] Machine learning for demand forecasting
- [ ] Mobile app integration

## 📞 Support

สำหรับคำถามหรือปัญหา:
- Open an issue: [GitHub Issues](https://github.com/colorbank/WMS-Core-notification/issues)
- Contact the development team

## 📄 License

ระบุ License ของโปรเจค (เช่น MIT, Apache 2.0, etc.)

## 👨‍💻 Authors

- **Development Team**: Colorbank
- **Current Maintainers**: [Team Members]

---

**Last Updated**: April 2026
**Version**: 1.0.0
