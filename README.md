# 🎬 MyMedia

A multimedia e-commerce platform built with .NET 8, simulating a real marketplace where suppliers list products and customers purchase them, with dedicated tooling for staff to manage the whole operation.

## ✨ Features

- Role-based experience for four user types: Anonymous, Client, Supplier, Employee/Admin
- Product catalog with hierarchical categories and subcategories
- Supplier product submission with an approval workflow (Pending → Active)
- Automatic final price calculation (base price + company margin)
- Simulated checkout and order tracking (Pending → Confirmed → Shipped)
- Purchase/sales history for clients and staff dashboards

## 🛠️ Architecture

The solution is split into **4 projects**, each with a clear responsibility:

- **MyMedia.API** — RESTful API (ASP.NET Core), the only component with database access on the public side
- **MyMedia.Frontend** — public storefront built with **Blazor Hybrid**, compiled to Web, Android, iOS, macOS and Tizen from a single codebase
- **MyMedia.Admin** — internal management console (Blazor Server) for staff, with direct database access for administrative operations
- **MyMedia.Shared** — shared models, DTOs and repository interfaces used across all projects

Other key design choices:
- **Repository pattern** for data access, backed by **Entity Framework Core** + **SQL Server**
- **State pattern** to manage product and order lifecycles
- Authentication via **JWT** + **.NET Identity Framework**, with role-based authorization policies

## 🚀 Running locally

```bash
git clone https://github.com/DiogoCoelho0000/MyMedia.git
cd MyMedia
dotnet restore
dotnet run --project MyMedia.API
```

> Requires .NET 8 SDK and SQL Server (LocalDB works out of the box).
