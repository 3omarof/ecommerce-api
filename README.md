# Talabat API - E-Commerce Platform Backend

A modern ASP.NET Core (.NET 8) e-commerce platform API built with a clean N-Tier architecture, featuring advanced caching strategies, secure authentication, and comprehensive order management.

## 📋 Table of Contents

- [Overview](#overview)
- [Technology Stack](#technology-stack)
- [Project Structure](#project-structure)
- [Architecture](#architecture)
- [Setup Instructions](#setup-instructions)
- [API Endpoints](#api-endpoints)
- [Key Features](#key-features)
- [Design Patterns](#design-patterns)
- [Data Models](#data-models)
- [Caching Strategy](#caching-strategy)
- [Database Schema](#database-schema)
- [Running the Application](#running-the-application)
- [Environment Configuration](#environment-configuration)
- [Security Features](#security-features)
- [Contributing](#contributing)

## 🎯 Overview

Talabat API is a production-ready e-commerce backend platform that demonstrates enterprise-level software architecture and best practices. It handles:

- **Product Catalog Management**: Browse, search, filter products with pagination
- **Basket Management**: Add/remove items with real-time price calculations
- **Order Management**: Create orders, track status, cancel orders
- **User Authentication**: JWT-based authentication with refresh tokens
- **Payment Processing**: Integration with Fawaterak payment gateway
- **Review System**: Product ratings and customer reviews
- **Wishlist**: Save favorite products
- **Inventory Management**: Stock tracking and reservation system

## 🛠 Technology Stack

### Backend Framework
- **ASP.NET Core 8** - Latest .NET framework
- **Entity Framework Core 8** - ORM for database access
- **SQL Server** - Primary database

### Caching & Data Storage
- **Redis** - Distributed caching and basket storage
- **StackExchange.Redis** - Redis client library

### Authentication & Security
- **ASP.NET Core Identity** - User management
- **JWT (JSON Web Tokens)** - API authentication
- **BCrypt** - Password hashing

### Additional Libraries
- **AutoMapper** - Object mapping
- **FluentValidation** - Input validation
- **Serilog** - Structured logging
- **Hangfire** - Background job processing
- **MediatR** - (Not used - Service Pattern instead)

### Development Tools
- **Swagger/OpenAPI** - API documentation
- **Postman** - API testing

## 📁 Project Structure

```
TalabatAPI/
│
├── TalabatAPI/                          # Presentation Layer (ASP.NET Core API)
│   ├── Controllers/                     # HTTP endpoints
│   │   ├── BasketController.cs
│   │   ├── OrdersController.cs
│   │   ├── AccountController.cs
│   │   ├── ProductsController.cs
│   │   ├── ReviewsController.cs
│   │   ├── WishlistController.cs
│   │   └── PaymentController.cs
│   ├── DTOs/                            # Data Transfer Objects for API contracts
│   │   ├── BasketDto.cs
│   │   ├── ProductDto.cs
│   │   └── ...
│   ├── Extensions/                      # Dependency injection & middleware setup
│   │   ├── ApplicationServicesExtensions.cs
│   │   ├── IdentityServicesExtensions.cs
│   │   └── ApplicationBuilderExtensions.cs
│   ├── Middleware/                      # Custom middleware
│   │   └── GlobalExceptionMiddleware.cs
│   ├── Caching/                         # Caching implementations
│   │   └── RedisDistributedCache.cs
│   ├── Jobs/                            # Hangfire background jobs
│   │   ├── DatabaseCleanupJob.cs
│   │   ├── ProductTrendsJob.cs
│   │   ├── PendingPaymentAutoCancellationJob.cs
│   │   └── PaymentReconciliationJob.cs
│   ├── Program.cs                       # Application entry point
│   └── appsettings.json                 # Configuration
│
├── Talabat.Services/                    # Service/Business Logic Layer
│   ├── Basket/
│   │   └── BasketService.cs             # Basket operations with Redis caching
│   ├── Orders/
│   │   ├── OrderService.cs              # Order creation, management, cancellation
│   │   └── OrderStateService.cs         # Order state transitions
│   ├── Auth/
│   │   ├── AccountService.cs            # User registration, login, tokens
│   │   ├── TokenService.cs              # JWT token generation
│   │   └── EmailService.cs              # Email notifications
│   ├── Catalog/
│   │   └── ProductCatalogService.cs     # Product retrieval, filtering
│   ├── Reviews/
│   │   └── ReviewService.cs             # Product reviews management
│   ├── Wishlist/
│   │   └── WishlistService.cs           # Wishlist operations
│   ├── Payments/
│   │   ├── FawaterakPaymentService.cs
│   │   ├── PaymentWebhookService.cs
│   │   └── PaymentHandlerService.cs
│   └── Resilience/
│       └── ConcurrencyRetryPolicy.cs
│
├── Talabat.Repos/                       # Data Access Layer (Repository Pattern)
│   ├── GenericRepository.cs             # Generic CRUD operations
│   ├── BasketRepository.cs              # Redis-based basket storage
│   ├── UnitOfWork.cs                    # Transaction management
│   └── Data/
│       ├── StoreDbContext.cs            # SQL Server DbContext
│       ├── AppIdentityDbContext.cs      # Identity DbContext
│       ├── Configurations/              # EF Core configurations
│       ├── Migrations/                  # Database migrations
│       └── DataSeed/                    # Initial data seeding
│
├── Talabat.core/                        # Core/Domain Layer
│   ├── Entites/                         # Domain models
│   │   ├── Product.cs
│   │   ├── Order.cs
│   │   ├── Basket.cs
│   │   ├── AppUser.cs
│   │   ├── ProductBrand.cs
│   │   ├── ProductCategory.cs
│   │   ├── DeliveryMethod.cs
│   │   ├── ProductReview.cs
│   │   └── Wishlist.cs
│   ├── Services.contract/               # Service interfaces
│   │   ├── IBasketService.cs
│   │   ├── IOrderService.cs
│   │   ├── IAccountService.cs
│   │   ├── IProductCatalogService.cs
│   │   └── ...
│   ├── Repositories.contract/           # Repository interfaces
│   │   ├── IGenericRepository.cs
│   │   ├── IBasketRepository.cs
│   │   └── IUnitOfWork.cs
│   ├── Specifications/                  # Query specifications
│   │   └── ProductSpecs/
│   ├── Shared/
│   │   ├── Results/                     # Result<T> for error handling
│   │   ├── Requests/                    # Request DTOs
│   │   ├── Errors/                      # Error definitions
│   │   └── Pagination/                  # Pagination utilities
│   └── Settings/                        # Configuration classes
│
└── README.md                            # This file
```

## 🏗 Architecture

### N-Tier Architecture Diagram

```
┌─────────────────────────────────────────┐
│   PRESENTATION LAYER (TalabatAPI)       │
│  - Controllers                          │
│  - DTOs                                 │
│  - Middleware                           │
│  - Dependency Injection                 │
└────────────────┬────────────────────────┘
                 │ depends on
┌────────────────▼────────────────────────┐
│  SERVICE LAYER (Talabat.Services)       │
│  - Business Logic                       │
│  - Result Pattern                       │
│  - Redis Caching (Read-Aside)           │
│  - Service Implementations              │
└────────────────┬────────────────────────┘
                 │ depends on
┌────────────────▼────────────────────────┐
│  REPOSITORY LAYER (Talabat.Repos)       │
│  - Generic Repository<T>                │
│  - Specialized Repositories             │
│  - Unit of Work                         │
│  - DbContext                            │
└────────────────┬────────────────────────┘
                 │ depends on
┌────────────────▼────────────────────────┐
│  CORE/DOMAIN LAYER (Talabat.core)       │
│  - Entities                             │
│  - Service Contracts (Interfaces)       │
│  - Repository Contracts                 │
│  - Specifications                       │
│  - DTOs                                 │
│  - Error Handling                       │
└─────────────────────────────────────────┘
```

### Layer Responsibilities

| Layer | Purpose | Technologies |
|-------|---------|--------------|
| **Presentation** | HTTP request/response handling, input validation | ASP.NET Core, Controllers, DTOs |
| **Service** | Business logic, error handling, caching orchestration | Service Pattern, Result<T>, Redis |
| **Repository** | Data access, persistence, transactions | EF Core, Unit of Work, Repositories |
| **Core** | Domain models, contracts, specifications | C# Entities, Interfaces, Specifications |

## 📥 Setup Instructions

### Prerequisites

- **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **SQL Server** - Express or Developer Edition
- **Redis** - [Download](https://redis.io/download) or use Docker
- **Git** - [Download](https://git-scm.com/)
- **Visual Studio 2022** or **VS Code** (optional)

### Installation Steps

1. **Clone the Repository**
```bash
git clone https://github.com/OsamaMohamedM/TalabatAPI.git
cd TalabatAPI
```

2. **Restore NuGet Packages**
```bash
dotnet restore
```

3. **Configure Connection Strings**

Edit `TalabatAPI/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=TalabatStore;Trusted_Connection=true;TrustServerCertificate=true;",
    "IdentityConnection": "Server=YOUR_SERVER;Database=TalabatIdentity;Trusted_Connection=true;TrustServerCertificate=true;",
    "Redis": "localhost:6379"
  },
  "Jwt": {
    "SecretKey": "your-secret-key-min-32-characters-long",
    "Issuer": "TalabatAPI",
    "Audience": "TalabatClients",
    "DurationInMinutes": 60,
    "RefreshTokenDurationInDays": 7
  },
  "Email": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SenderEmail": "your-email@gmail.com",
    "SenderPassword": "your-app-password"
  }
}
```

4. **Apply Database Migrations**
```bash
dotnet ef database update --context StoreDbContext --project Talabat.Repos
dotnet ef database update --context AppIdentityDbContext --project Talabat.Repos
```

5. **Run the Application**
```bash
cd TalabatAPI
dotnet run
```

The API will be available at `https://localhost:5001` with Swagger documentation at `https://localhost:5001/swagger`

## 🔌 API Endpoints

### Authentication Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/account/register` | Register new user |
| POST | `/api/account/login` | User login |
| POST | `/api/account/refresh-token` | Refresh JWT token |
| POST | `/api/account/revoke-token` | Revoke refresh token |
| POST | `/api/account/confirm-email` | Confirm email with OTP |

### Basket Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/basket?id={basketId}` | Get basket details |
| POST | `/api/basket/add-item` | Add item to basket |
| POST | `/api/basket` | Update basket |
| DELETE | `/api/basket?id={basketId}` | Delete basket |

### Product Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/products` | Get all products (paginated) |
| GET | `/api/products/{id}` | Get product by ID |
| GET | `/api/products/brands` | Get all brands |
| GET | `/api/products/categories` | Get all categories |

### Order Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/orders` | Create order (checkout) |
| GET | `/api/orders` | Get user's orders |
| GET | `/api/orders/{id}` | Get order by ID |
| POST | `/api/orders/{id}/cancel` | Cancel order |
| GET | `/api/orders/{id}/summary` | Get order summary |

### Review Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/reviews` | Add product review |
| GET | `/api/reviews/product/{productId}` | Get product reviews |

### Wishlist Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/wishlist` | Get user's wishlist |
| POST | `/api/wishlist/add/{productId}` | Add to wishlist |
| DELETE | `/api/wishlist/remove/{productId}` | Remove from wishlist |

## ✨ Key Features

### 1. **Basket Management with Redis Caching**
- Add/remove items with real-time quantity updates
- Product information cached for 15 minutes
- Automatic price updates from database
- Session-based basket storage

### 2. **Order Management**
- Create orders with delivery method selection
- Track order status (Pending, Processing, Shipped, Delivered)
- Cancel orders within 30-minute window
- Inventory reservation system

### 3. **Authentication & Security**
- JWT-based authentication
- Refresh token mechanism
- Email confirmation with OTP
- Password reset functionality
- Role-based access control

### 4. **Product Catalog**
- Pagination and filtering
- Search by brand, category, price range
- Product ratings and reviews
- Stock availability tracking
- Image URL management

### 5. **Payment Integration**
- Fawaterak payment gateway integration
- Online and cash payment options
- Payment status tracking
- Invoice generation
- Webhook validation

### 6. **Background Jobs**
- Database cleanup (archived orders)
- Product trends calculation
- Pending payment auto-cancellation
- Payment reconciliation

## 🎨 Design Patterns

### 1. **Repository Pattern**
```csharp
IGenericRepository<Product> productRepo;
var products = await productRepo.GetAllAsync();
var product = await productRepo.GetByIdAsync(id);
```

### 2. **Specification Pattern**
```csharp
var spec = new ProductWithCategoryAndBrandSpecification();
var product = await productRepo.GetByIdWithSpecAsync(spec);
```

### 3. **Result Pattern** (Railway-Oriented Programming)
```csharp
public async Task<Result<BasketDto>> UpdateBasketAsync(BasketDto basketDto)
{
    if (basketDto is null)
        return Result<BasketDto>.Failure(new Error("Basket.Invalid", "..."));

    // Business logic
    return Result<BasketDto>.Success(basket);
}
```

### 4. **Unit of Work Pattern**
```csharp
using (var uow = _unitOfWork)
{
    await uow.BeginTransactionAsync();
    try
    {
        _productRepo.Update(product);
        _orderRepo.Add(order);
        await uow.SaveChangesAsync();
        await uow.CommitAsync();
    }
    catch
    {
        await uow.RollbackAsync();
        throw;
    }
}
```

### 5. **Service Pattern** (No MediatR/CQRS)
- Services handle business logic
- Dependencies injected via constructor
- Clear separation between layers
- Easier to understand and test

### 6. **Dependency Injection**
```csharp
services.AddScoped<IBasketService, BasketService>();
services.AddScoped<IOrderService, OrderService>();
services.AddScoped<IGenericRepository<>, GenericRepository<>>();
```

## 📊 Data Models

### Product Entity
```csharp
public class Product : BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string PictureUrl { get; set; }
    public decimal Price { get; set; }

    public int OnHandQuantity { get; set; }
    public int ReservedQuantity { get; set; }
    public int AvailableQuantity => OnHandQuantity - ReservedQuantity;

    public Guid BrandId { get; set; }
    public ProductBrand ProductBrand { get; set; }

    public Guid CategoryId { get; set; }
    public ProductCategory ProductCategory { get; set; }

    // Business methods
    public Result Reserve(int quantity) { ... }
    public Result ConfirmReservation(int quantity) { ... }
}
```

### Order Entity
```csharp
public class Order : BaseEntity
{
    public Guid UserId { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime OrderDate { get; set; }

    public List<OrderItem> Items { get; set; }
    public Address ShippingAddress { get; set; }
    public DeliveryMethod DeliveryMethod { get; set; }

    public decimal Subtotal { get; set; }
    public decimal GetTotal() => Subtotal + DeliveryMethod.Cost;
}
```

### Basket Entity
```csharp
public class Basket : BaseEntity
{
    public Guid? DeliveryMethodId { get; set; }
    public ICollection<BasketItem> Items { get; set; } = new List<BasketItem>();
}
```

## 💾 Caching Strategy

### Read-Aside (Cache-Aside) Pattern

```
Request for Product
    ↓
Check Redis Cache
    ├─ HIT: Return from cache
    └─ MISS:
        ↓
    Fetch from Database
        ↓
    Store in Redis (15 min TTL)
        ↓
    Return to client
```

### Cache Configuration

| Entity | TTL | Key Pattern | Use Case |
|--------|-----|-------------|----------|
| Product | 15 min | `product:{productId}` | Catalog browsing |
| Basket | 30 days | `basket-{basketId}` | Session storage |
| User | None | Stored in Identity DB | Authentication |

### Bypass Cache for Checkout

```csharp
// During order creation - bypass cache for fresh prices
var products = await _productRepo.GetByIdsAsync(productIds);
// Not using cache - ensures data integrity
```

## 🗄 Database Schema

### Core Tables

| Table | Purpose |
|-------|---------|
| `Products` | Product catalog |
| `ProductBrands` | Product brands |
| `ProductCategories` | Product categories |
| `Orders` | Customer orders |
| `OrderItems` | Order line items |
| `Baskets` | Shopping baskets |
| `BasketItems` | Basket items |
| `DeliveryMethods` | Shipping options |
| `AspNetUsers` | User accounts |
| `AspNetRoles` | User roles |
| `ProductReviews` | Product ratings |
| `Wishlists` | User wishlists |

### Relationships

```
Products (1) ──→ (M) OrderItems
Products (1) ──→ (M) BasketItems
Products (1) ──→ (M) ProductReviews

Orders (1) ──→ (M) OrderItems
Orders (M) ──→ (1) DeliveryMethods
Orders (M) ──→ (1) AspNetUsers

Baskets (1) ──→ (M) BasketItems
Baskets (M) ──→ (1) DeliveryMethods

ProductBrands (1) ──→ (M) Products
ProductCategories (1) ──→ (M) Products

AspNetUsers (1) ──→ (M) Orders
AspNetUsers (1) ──→ (M) ProductReviews
```

## 🚀 Running the Application

### Development Mode

```bash
cd TalabatAPI
dotnet run
```

### Production Mode

```bash
cd TalabatAPI
dotnet publish -c Release -o ./publish
cd publish
dotnet TalabatAPI.dll
```

### With Docker (Optional)

```bash
docker-compose up -d
```

### API Testing

1. **Via Swagger UI**: `https://localhost:5001/swagger`
2. **Via Postman**: Import collection from documentation
3. **Via cURL**:
```bash
curl -X GET "https://localhost:5001/api/products" -H "accept: application/json"
```

## ⚙ Environment Configuration

### appsettings.json Structure

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TalabatStore;...",
    "IdentityConnection": "Server=localhost;Database=TalabatIdentity;...",
    "Redis": "localhost:6379"
  },
  "Jwt": {
    "SecretKey": "your-secret-key-minimum-32-characters",
    "Issuer": "TalabatAPI",
    "Audience": "TalabatClients",
    "DurationInMinutes": 60,
    "RefreshTokenDurationInDays": 7
  },
  "Email": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SenderEmail": "your-email@gmail.com",
    "SenderPassword": "your-app-password"
  },
  "Fawaterak": {
    "ApiKey": "your-api-key",
    "BaseUrl": "https://api.fawaterak.com"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  }
}
```

### Environment Variables

For security, use environment variables for sensitive data:

```bash
# Windows PowerShell
$env:Jwt__SecretKey = "your-secret-key"
$env:ConnectionStrings__DefaultConnection = "your-connection-string"

# Linux/Mac
export Jwt__SecretKey="your-secret-key"
export ConnectionStrings__DefaultConnection="your-connection-string"
```

## 🔒 Security Features

### 1. **Input Validation**
- FluentValidation on all DTOs
- Model state validation in controllers
- Custom validation rules for business logic

### 2. **Authentication**
- JWT tokens with expiration
- Refresh token rotation
- Token revocation support
- Email confirmation requirement

### 3. **Authorization**
- Role-based access control
- Claim-based authorization
- User ownership validation

### 4. **Data Protection**
- Password hashing with BCrypt
- Encrypted sensitive data
- HTTPS enforcement

### 5. **API Security**
- CORS configuration
- Rate limiting (via middleware)
- Request validation
- SQL injection prevention (via EF Core)

### 6. **Cache Security**
- Cache bypass for checkout (price integrity)
- Sensitive data not cached
- TTL-based expiration

## 📝 API Request/Response Examples

### Login Request

```bash
POST /api/account/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePassword123!"
}
```

### Login Response

```json
{
  "statusCode": 200,
  "isSuccess": true,
  "message": "Login successful",
  "data": {
    "id": "550e8400-e29b-41d4-a716-446655440000",
    "email": "user@example.com",
    "displayName": "John Doe",
    "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "refreshToken": "550e8400-e29b-41d4-a716-446655440000"
  }
}
```

### Add to Basket Request

```bash
POST /api/basket/add-item?basketId=550e8400-e29b-41d4-a716-446655440000
Content-Type: application/json
Authorization: Bearer {accessToken}

{
  "productId": "660e8400-e29b-41d4-a716-446655440001",
  "quantity": 2
}
```

### Add to Basket Response

```json
{
  "statusCode": 200,
  "isSuccess": true,
  "message": "Item added to basket",
  "data": {
    "id": "550e8400-e29b-41d4-a716-446655440000",
    "deliveryMethodId": null,
    "items": [
      {
        "productId": "660e8400-e29b-41d4-a716-446655440001",
        "productName": "Wireless Headphones",
        "imageUrl": "https://example.com/product.jpg",
        "unitPrice": 49.99,
        "quantity": 2,
        "lineTotal": 99.98
      }
    ],
    "totalAmount": 99.98
  }
}
```

### Create Order Request

```bash
POST /api/orders
Content-Type: application/json
Authorization: Bearer {accessToken}

{
  "basketId": "550e8400-e29b-41d4-a716-446655440000",
  "deliveryMethodId": "770e8400-e29b-41d4-a716-446655440001",
  "shippingAddress": {
    "street": "123 Main St",
    "city": "Cairo",
    "state": "Cairo",
    "zipCode": "11511",
    "country": "Egypt"
  },
  "paymentType": 0,
  "userEmail": "user@example.com"
}
```

## 🧪 Testing

### Unit Testing Approach

```csharp
[TestClass]
public class BasketServiceTests
{
    private IBasketService _service;
    private Mock<IBasketRepository> _mockRepo;

    [TestInitialize]
    public void Setup()
    {
        _mockRepo = new Mock<IBasketRepository>();
        _service = new BasketService(_mockRepo.Object, ...);
    }

    [TestMethod]
    public async Task UpdateBasketAsync_WithValidBasket_ReturnsSuccess()
    {
        // Arrange
        var basketDto = new BasketDto { ... };

        // Act
        var result = await _service.UpdateBasketAsync(basketDto);

        // Assert
        Assert.IsTrue(result.IsSuccess);
    }
}
```

## 📚 Documentation

- **Swagger/OpenAPI**: Available at `/swagger` endpoint
- **Architecture Diagram**: See `arch.md`
- **API Postman Collection**: Available in repository

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit changes (`git commit -m 'Add amazing feature'`)
4. Push to branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

### Code Standards

- Follow C# coding conventions
- Use meaningful variable names
- Add XML documentation for public methods
- Include unit tests for new features
- Keep methods focused and small
- Use SOLID principles

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🙏 Acknowledgments

- Built with ASP.NET Core and Entity Framework Core
- Redis caching implementation
- Fawaterak payment integration
- Community best practices

## 📞 Support

For support, please:
1. Check existing GitHub Issues
2. Create a new issue with detailed description
3. Include error messages and reproduction steps
4. Tag with appropriate labels

---

**Last Updated**: 2024
**Version**: 1.0.0
**Status**: Active Development