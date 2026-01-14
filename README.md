# Restaurants API

A comprehensive RESTful API for managing restaurants and dishes, built with ASP.NET Core 10.0 following Clean Architecture principles and Domain-Driven Design (DDD) patterns.

## 📋 Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Technology Stack](#technology-stack)
- [Architecture](#architecture)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Configuration](#configuration)
- [Running the Application](#running-the-application)
- [API Endpoints](#api-endpoints)
- [Project Structure](#project-structure)

## 🎯 Overview

The Restaurants API is a robust backend solution that enables users to manage restaurant information and their associated dishes. Built with modern .NET technologies, it provides a scalable and maintainable codebase with comprehensive CRUD operations, user authentication, and authorization features.

## ✨ Features

- **Restaurant Management**
  - Create, read, update, and delete restaurants
  - View all restaurants with pagination support
  - Get detailed information about specific restaurants
  - Restaurant ownership and authorization

- **Dish Management**
  - Add dishes to restaurants
  - Retrieve all dishes for a specific restaurant
  - Get individual dish details
  - Delete all dishes from a restaurant

- **User Authentication & Authorization**
  - Identity-based authentication using ASP.NET Core Identity
  - Role-based access control
  - Owner-based authorization for restaurant operations
  - Custom claims principal factory

- **API Documentation**
  - Interactive Swagger UI
  - OpenAPI specification
  - Comprehensive endpoint documentation

## 🛠 Technology Stack

- **Framework**: .NET 10.0
- **API**: ASP.NET Core Web API
- **ORM**: Entity Framework Core 10.0
- **Database**: SQL Server
- **Authentication**: ASP.NET Core Identity
- **Logging**: Serilog
- **Documentation**: Swagger/Swashbuckle
- **Architecture Patterns**:
  - Clean Architecture
  - CQRS (Command Query Responsibility Segregation) with MediatR
  - Repository Pattern
  - Domain-Driven Design (DDD)
- **Libraries**:
  - AutoMapper (for object mapping)
  - FluentValidation (for input validation)
  - MediatR (for CQRS implementation)

## 🏗 Architecture

The project follows Clean Architecture principles with clear separation of concerns:

```
Restaurants-Api/
├── Restaurant.Domain/          # Domain entities and interfaces
├── Restaurant.Application/     # Business logic and CQRS handlers
├── Restaurant.Infrastructure/  # Data access and external services
└── Restaurants_API/           # Presentation layer (API controllers)
```

### Layers Description

- **Domain Layer**: Contains core business entities (Restaurant, Dish, User, Address) and domain interfaces
- **Application Layer**: Implements CQRS commands and queries, DTOs, and business logic validation
- **Infrastructure Layer**: Provides data persistence, database context, repositories, and external service implementations
- **API Layer**: Exposes REST endpoints, handles HTTP requests/responses, and configures middleware

## 📦 Prerequisites

Before running this application, ensure you have the following installed:

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or SQL Server Express)
- [Visual Studio 2025](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)
- [Git](https://git-scm.com/)

## 🚀 Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/MahmoudAbdelrahman2002/Restaurants-Api.git
   cd Restaurants-Api
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Update database connection string**
   
   Edit `Restaurants_API/appsettings.Development.json` and update the connection string:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=YOUR_SERVER;Database=RestaurantsDB;Trusted_Connection=True;Encrypt=False;MultipleActiveResultSets=True;"
     }
   }
   ```

4. **Apply database migrations**
   ```bash
   dotnet ef database update --project Restaurant.Infrastructure --startup-project Restaurants_API
   ```

## ⚙ Configuration

### Database Configuration

The application uses SQL Server as the database. Configure your connection string in:
- `appsettings.Development.json` for development environment
- `appsettings.json` for production environment

### Logging Configuration

Serilog is configured for structured logging. You can customize logging levels in the `appsettings.json` file:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

## 🏃 Running the Application

1. **Using .NET CLI**
   ```bash
   cd Restaurants_API
   dotnet run
   ```

2. **Using Visual Studio**
   - Open `Restaurants.slnx`
   - Press F5 or click "Run"

3. **Access the API**
   - Swagger UI: `https://localhost:PORT/` (default homepage)
   - API Base URL: `https://localhost:PORT/api/`

The application will automatically seed initial data on startup.

## 📡 API Endpoints

### Restaurants

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/restaurants` | Get all restaurants | No |
| GET | `/api/restaurants/{id}` | Get restaurant by ID | Yes |
| POST | `/api/restaurants` | Create new restaurant | Yes |
| PUT | `/api/restaurants/{id}` | Update restaurant | Yes (Owner) |
| DELETE | `/api/restaurants/{id}` | Delete restaurant | Yes (Owner) |

### Dishes

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/restaurants/{restaurantId}/dishes` | Get all dishes for a restaurant | Yes |
| GET | `/api/restaurants/{restaurantId}/dishes/{dishId}` | Get specific dish | Yes |
| POST | `/api/restaurants/{restaurantId}/dishes` | Create new dish | Yes |
| DELETE | `/api/restaurants/{restaurantId}/dishes` | Delete all dishes | Yes |

### Identity

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/identity/register` | Register new user |
| POST | `/api/identity/login` | User login |

## 📁 Project Structure

```
Restaurants-Api/
│
├── Restaurant.Domain/
│   ├── Entities/                # Domain entities (Restaurant, Dish, User, Address)
│   ├── Interfaces/              # Domain interfaces
│   ├── Repository/              # Repository interfaces
│   └── Constants/               # Domain constants (UserRoles, etc.)
│
├── Restaurant.Application/
│   ├── Command/                 # CQRS Commands
│   │   ├── CreateRestaurant/
│   │   ├── UpdateRestaurant/
│   │   └── DeleteRestaurant/
│   ├── Queries/                 # CQRS Queries
│   │   ├── GetAllRestaurants/
│   │   └── GetRestaurantById/
│   ├── Dishes/                  # Dish-related commands and queries
│   ├── Restaurants/             # Restaurant DTOs and mappings
│   ├── Users/                   # User-related logic
│   └── Extensions/              # Application service extensions
│
├── Restaurant.Infrastructure/
│   ├── Persistence/             # DbContext and configurations
│   ├── Repository/              # Repository implementations
│   ├── Seeders/                 # Database seeders
│   ├── Migrations/              # EF Core migrations
│   ├── Authorization/           # Authorization services
│   └── Extensions/              # Infrastructure service extensions
│
└── Restaurants_API/
    ├── Controllers/             # API Controllers
    │   ├── RestaurantsController.cs
    │   ├── DishesController.cs
    │   └── IdentityController.cs
    ├── Extensions/              # API service extensions
    ├── Program.cs               # Application entry point
    └── appsettings.json         # Configuration files
```

## 🔑 Key Entities

### Restaurant
- Id, Name, Description, Category
- HasDelivery, ContactEmail, ContactNumber
- Address (value object)
- Collection of Dishes
- Owner (User)

### Dish
- Id, Name, Description
- KiloCalories, Price
- RestaurantId (foreign key)

### User
- ASP.NET Core Identity User
- Owns restaurants

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 👤 Author

**Mahmoud Abdelrahman**
- GitHub: [@MahmoudAbdelrahman2002](https://github.com/MahmoudAbdelrahman2002)

## 🙏 Acknowledgments

- Built with ASP.NET Core
- Follows Clean Architecture principles
- Implements CQRS pattern with MediatR
- Uses Entity Framework Core for data access

---

⭐ If you find this project useful, please consider giving it a star!
