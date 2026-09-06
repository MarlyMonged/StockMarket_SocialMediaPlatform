# StockMarket Social Media Platform 📈

A RESTful Web API built with **ASP.NET Core** that combines stock management with social interaction through comments. The platform provides secure user authentication, stock CRUD operations, stock search, and comment management through a structured backend architecture.

The project demonstrates practical implementation of **JWT authentication, ASP.NET Core Identity, Entity Framework Core, Repository Pattern, Unit of Work, DTOs, AutoMapper, and SQL Server**.

---

## ✨ Features

* 🔐 User registration and login
* 🎫 JWT-based authentication
* 👥 Role-based authorization
* 📈 Full CRUD operations for stocks
* 🔎 Search stocks by symbol
* 💬 Create, retrieve, update, and delete comments
* 🔗 Retrieve stocks together with their comments
* 🗂️ DTOs for API request and response models
* 🔀 AutoMapper for Entity ↔ DTO mapping
* 🗃️ Generic Repository Pattern
* 🏗️ Unit of Work Pattern
* 💉 Dependency Injection
* 🗄️ Entity Framework Core with SQL Server
* 🔄 EF Core Migrations
* 🧩 Separation of concerns using interfaces, repositories, and services
* 📖 Swagger / OpenAPI API documentation

---

## 🏗️ Architecture

The application follows a layered backend structure:

```text
Client
   │
   ▼
Controllers
   │
   ▼
Services / Unit of Work
   │
   ▼
Repositories
   │
   ▼
Entity Framework Core
   │
   ▼
SQL Server
```

### Controllers

The API contains dedicated controllers for:

* Authentication
* Stocks
* Comments

```text
Controllers
├── AuthController
├── StocksController
└── CommentsController
```

The controllers are responsible for handling HTTP requests and delegating application operations to the appropriate services or repositories.

---

## 🔐 Authentication & Authorization

Authentication is implemented using **ASP.NET Core Identity** and **JWT Bearer Authentication**.

### Authentication Endpoints

```text
POST /api/Auth/Register
POST /api/Auth/Login
```

The login process validates the user's credentials and returns an authenticated response containing the required authentication information.

Administrative functionality is protected using role-based authorization. For example, adding roles requires the **Admin** role.

### Authentication Flow

```text
User
  │
  ▼
Register / Login
  │
  ▼
ASP.NET Core Identity
  │
  ▼
JWT Token
  │
  ▼
Authenticated API Requests
```

---

## 📈 Stock Management

The API provides complete CRUD functionality for stock entities.

### Available Operations

```text
GET     /api/Stocks/GetAllStocks
GET     /api/Stocks/GetStockById/{id}
GET     /api/Stocks/GetByName/{name}
POST    /api/Stocks/CreateStock
PUT     /api/Stocks/UpdateStock/{id}
DELETE  /api/Stocks/DeleteStock/{id}
```

The API also supports retrieving stocks together with their related comments:

```text
GET /api/Stocks/GetAllStocksWithComments
GET /api/Stocks/GetStockByIdWithComments/{id}
```

These operations are implemented through the Unit of Work and repository layers rather than accessing the database directly from the controller.

---

## 💬 Comment System

Users can interact with stocks through a dedicated comment system.

### Comment Operations

```text
GET     /api/Comments/GetAllComments
GET     /api/Comments/GetCommentById/{id}
GET     /api/Comments/GetCommentByStockId/{id}
POST    /api/Comments/CreateComment
PUT     /api/Comments/UpdateComment/{id}
DELETE  /api/Comments/DeleteComment/{id}
```

The API validates the associated stock before creating a comment, ensuring that comments reference existing stocks.

---

## 🗂️ Repository & Unit of Work

The project uses both the **Repository Pattern** and **Unit of Work Pattern** to abstract data access.

### Repository Structure

```text
Interfaces
├── IGenericRepository
├── IStockRepository
├── ICommentRepository
└── IUnitOfWork

Repositories
├── GenericRepository
├── StockRepository
├── CommentRepository
└── UnitOfWork
```

The Generic Repository provides reusable data-access operations, while specialized repositories contain stock- and comment-specific operations. The Unit of Work coordinates repositories and provides a centralized save operation.

### Request Flow

```text
StocksController
       │
       ▼
   IUnitOfWork
       │
       ▼
  StockRepository
       │
       ▼
 ApplicationDbContext
       │
       ▼
    SQL Server
```

---

## 🔄 DTOs & AutoMapper

The API uses **DTOs** to separate external API contracts from internal entity models.

DTOs are organized into separate areas:

```text
Dtos
├── Account
├── Comment
└── Stock
```

Examples include:

* `RegisterDto`
* `LoginDto`
* `CreateStockDto`
* `UpdateStockDto`
* `StockDto`
* `CreateCommentDto`
* `UpdateCommentDto`
* `CommentDto`

AutoMapper is used to convert between entities and DTOs, keeping controllers cleaner and reducing manual mapping code.

---

## 🗄️ Database

The application uses **SQL Server** with **Entity Framework Core**.

EF Core handles:

* Database access
* Entity relationships
* CRUD operations
* Migrations
* Data persistence

The project includes an EF Core `Migrations` folder for database versioning.

---

## 🧱 Domain Models

The main domain models include:

```text
Models
├── ApplicationUser
├── AuthModel
├── Stock
├── Comment
└── AddRole
```

The `Stock` and `Comment` entities form the core of the social stock-market functionality, while `ApplicationUser` integrates user management with ASP.NET Core Identity.

---

## 🛠️ Technologies

| Technology                    | Usage                    |
| ----------------------------- | ------------------------ |
| **C#**                        | Programming language     |
| **.NET 10**                   | Application framework    |
| **ASP.NET Core Web API**      | RESTful API              |
| **ASP.NET Core Identity**     | User management          |
| **JWT Bearer Authentication** | Authentication           |
| **Entity Framework Core 10**  | ORM / Data Access        |
| **SQL Server**                | Database                 |
| **AutoMapper**                | Object mapping           |
| **Repository Pattern**        | Data access abstraction  |
| **Unit of Work Pattern**      | Transaction coordination |
| **Dependency Injection**      | Dependency management    |
| **Swagger / OpenAPI**         | API documentation        |
| **Git & GitHub**              | Version control          |

The current project configuration targets `.NET 10` and includes the corresponding ASP.NET Core, EF Core, Identity, JWT, AutoMapper, SQL Server, and Swagger packages.

---

## 📁 Project Structure

```text
StockMarket_SocialMediaPlatform
│
├── Controllers
│   ├── AuthController.cs
│   ├── StocksController.cs
│   └── CommentsController.cs
│
├── Data
│   └── ApplicationDbContext.cs
│
├── Dtos
│   ├── Account
│   ├── Comment
│   ├── Stock
│   └── LoginDto.cs
│
├── Helpers
│
├── Interfaces
│   ├── IGenericRepository.cs
│   ├── IStockRepository.cs
│   ├── ICommentRepository.cs
│   └── IUnitOfWork.cs
│
├── Migrations
│
├── Models
│   ├── ApplicationUser.cs
│   ├── AuthModel.cs
│   ├── Stock.cs
│   ├── Comment.cs
│   └── AddRole.cs
│
├── Repositories
│   ├── GenericRepository.cs
│   ├── StockRepository.cs
│   ├── CommentRepository.cs
│   └── UnitOfWork.cs
│
├── Services
│   ├── AuthService.cs
│   ├── IAuthService.cs
│   ├── JwtService.cs
│   └── IJwtService.cs
│
├── MappingProfile.cs
├── Program.cs
└── StockMarket_SocialMediaPlatform.csproj
```

The repository structure currently reflects this separation between controllers, DTOs, models, interfaces, repositories, services, and migrations.

---

## ⚙️ Getting Started

### Prerequisites

Make sure you have installed:

* **.NET 10 SDK**
* **SQL Server**
* **Visual Studio 2022/2026** or **VS Code**
* **Git**

### 1. Clone the Repository

```bash
git clone https://github.com/MarlyMonged/StockMarket_SocialMediaPlatform.git
cd StockMarket_SocialMediaPlatform
```

### 2. Configure the Database

Update the SQL Server connection string in:

```text
appsettings.json
```

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_CONNECTION_STRING"
  }
}
```

Replace `YOUR_CONNECTION_STRING` with your SQL Server connection string.

### 3. Apply EF Core Migrations

```bash
dotnet ef database update
```

### 4. Run the API

```bash
dotnet run
```

---

## 📖 API Documentation

After running the application, use the configured **Swagger / OpenAPI** interface to explore and test the API endpoints.

Typical workflow:

```text
1. Register
      ↓
2. Login
      ↓
3. Receive JWT
      ↓
4. Authorize API requests
      ↓
5. Manage Stocks
      ↓
6. Add / Manage Comments
```

---

## 🎯 Project Goals

This project was built to practice and demonstrate practical backend development concepts, including:

* RESTful API development
* ASP.NET Core Web API
* JWT Authentication
* ASP.NET Core Identity
* Entity Framework Core
* SQL Server
* DTOs
* AutoMapper
* Repository Pattern
* Unit of Work Pattern
* Generic Repository
* Dependency Injection
* Service Layer
* Database Migrations
* Relational data modeling
* Separation of concerns

---

## 🚀 Future Improvements

Possible future enhancements include:

* 📄 Pagination and filtering
* 🔎 Advanced stock search
* 📊 Stock price history and analytics
* 💬 Comment pagination
* ❤️ Likes/upvotes for comments
* 👤 User profiles
* 👥 Follow/follower functionality
* 🔔 Notifications
* 🧪 Unit and integration testing
* 🚦 Rate limiting
* 🐳 Docker support
* 🔄 CI/CD pipeline

---

## 👨‍💻 Author

**Marly Monged**

.NET Developer focused on building backend applications using:

**C# · ASP.NET Core · Entity Framework Core · SQL Server · REST APIs**

---

## 🔗 Repository

https://github.com/MarlyMonged/StockMarket_SocialMediaPlatform
