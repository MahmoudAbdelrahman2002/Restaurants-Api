# Restaurants Platform

A full-stack restaurants management system built with **Clean Architecture**, **ASP.NET Core**, and **Azure**.

Guests browse restaurants and menus with **no account**.  
A single **Owner** dashboard manages restaurants, dishes, categories, logos, and dish photos.

**Live API (Azure):** [restaurants-api](https://restaurants-api-hdgrekffeseeayck.italynorth-01.azurewebsites.net)

---

## Features

| Area | What it does |
|------|----------------|
| **Browse** | Public list + details, search by restaurant, dish, city, or cuisine (English & Arabic) |
| **Owner dashboard** | Login only for the seeded Owner account |
| **Restaurants** | Full CRUD, unique names, logo upload to Azure Blob |
| **Dishes** | Add / delete (per dish or clear menu), unique name per restaurant, photo upload |
| **Categories** | Full CRUD lookup table; restaurants linked via FK |
| **Auth** | ASP.NET Core Identity + JWT; Owner-only mutating endpoints |
| **Azure** | App Service, Azure SQL, Blob Storage (logos + dishes containers) |

---

## Architecture (Clean Architecture)

```
Restaurants/
├── Restaurant.Domain/           # Entities, repository interfaces, domain services
├── Restaurant.Application/      # CQRS (MediatR), validators, DTOs, AutoMapper
├── Restaurant.Infrastructure/   # EF Core, Identity, Blob Storage, seeding
├── Restaurants_API/             # REST API (presentation)
└── Restaurants.Mvc/             # MVC UI that consumes the API
```

**Flow:** Controllers → MediatR commands/queries → handlers → repositories / Blob → SQL / Azure Storage

Business rules live in the **Application** layer — not in controllers.

---

## Tech stack

- **.NET 10** · ASP.NET Core Web API · ASP.NET Core MVC  
- **EF Core** · SQL Server / Azure SQL  
- **MediatR** (CQRS) · **FluentValidation** · **AutoMapper**  
- **ASP.NET Core Identity** (JWT)  
- **Azure Blob Storage** · Serilog · Swagger  

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB / Express / full) **or** Azure SQL
- Azure Storage account (for logos & dish photos) — optional for browse-only local runs

---

## Quick start (local)

### 1. Clone

```bash
git clone https://github.com/MahmoudAbdelrahman2002/Restaurants-Api.git
cd Restaurants-Api
```

### 2. Configure secrets (do not commit real keys)

Use [User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets) for the API project:

```bash
cd Restaurants_API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_SQL_CONNECTION"
dotnet user-secrets set "BlobStorage:ConnectionString" "YOUR_BLOB_CONNECTION"
dotnet user-secrets set "BlobStorage:LogosContainerName" "logos-public"
dotnet user-secrets set "BlobStorage:DishesContainerName" "dishes"
dotnet user-secrets set "Seed:Owner:Email" "mwahi@restaurants.com"
dotnet user-secrets set "Seed:Owner:Password" "YOUR_STRONG_PASSWORD"
```

`appsettings.Development.json` uses placeholders on purpose so secrets never go to GitHub.

### 3. Run API

```bash
cd Restaurants_API
dotnet run
```

- Swagger: `https://localhost:7282` (or the port in `launchSettings.json`)  
- On startup: EF migrations + seed Owner + categories + demo restaurants

### 4. Run MVC

```bash
cd Restaurants.Mvc
dotnet run
```

Set `ApiBaseUrl` in `Restaurants.Mvc/appsettings.json` (or Development) to your API URL.

Open the MVC URL → **Browse** as guest, or **Dashboard** → Owner login.

---

## Demo accounts

| Role | Access |
|------|--------|
| **Guest** | Browse & search only — no registration |
| **Owner** | Full dashboard (created by seeder only) |

Owner email/password come from `Seed:Owner:*` (User Secrets / Azure App Settings).

---

## Main API endpoints

| Method | Route | Auth |
|--------|--------|------|
| `GET` | `/api/restaurants` | Anonymous |
| `GET` | `/api/restaurants/{id}` | Anonymous |
| `POST/PUT/DELETE` | `/api/restaurants/...` | Owner |
| `POST` | `/api/restaurants/{id}/logo` | Owner |
| `GET/POST/DELETE` | `/api/restaurants/{id}/dishes/...` | Guest read / Owner write |
| `POST` | `/api/restaurants/{id}/dishes/{dishId}/photo` | Owner |
| `GET/POST/PUT/DELETE` | `/api/categories` | Guest read / Owner write |
| `POST` | `/api/identity/login` | Public |

Full interactive docs: Swagger UI on the API root.

---

## Azure deployment

| Resource | Use |
|----------|-----|
| **App Service** | Host `Restaurants_API` (and optionally `Restaurants.Mvc`) |
| **Azure SQL** | Database (`ConnectionStrings__DefaultConnection`) |
| **Blob Storage** | `logos-public` + `dishes` containers |
| **App Settings** | Connection strings, Blob config, Seed Owner credentials |

Important App Settings (API):

```text
ConnectionStrings__DefaultConnection
BlobStorage__ConnectionString
BlobStorage__LogosContainerName=logos-public
BlobStorage__DishesContainerName=dishes
Seed__Owner__Email
Seed__Owner__Password
```

More detail: see [`DEPLOY_AZURE.md`](DEPLOY_AZURE.md).

---

## Domain rules worth noting

- Restaurant **name** is unique globally  
- Dish **name** is unique **per restaurant**  
- Category names are unique; cannot delete a category still used by restaurants  
- Guests never register — only the seeded Owner manages data  

---

## Project structure (high level)

```
Restaurant.Domain/          Entities (Restaurant, Dish, Category, User), interfaces
Restaurant.Application/     Commands / Queries / Validators / DTOs
Restaurant.Infrastructure/  DbContext, Repositories, BlobStorageService, Seeder, Migrations
Restaurants_API/            Controllers, Swagger, exception handling
Restaurants.Mvc/            Views + HttpClient services calling the API
```

---

## Security note

Never commit Azure Storage keys, SQL passwords, or Instrumentation Keys.  
Use **User Secrets** locally and **Azure App Service Configuration** in production.  
If a key was ever pushed to GitHub, **rotate it** in Azure Portal.

---

## Author

**Mahmoud Abdelrahman**  
GitHub: [MahmoudAbdelrahman2002](https://github.com/MahmoudAbdelrahman2002)

Built to demonstrate **Clean Architecture**, **CQRS**, and **Azure** (App Service + SQL + Blob) in a real end-to-end product.

---

## License

This project is for portfolio / educational use unless otherwise specified.
