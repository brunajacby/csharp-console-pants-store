# 👖 Pants Store – C# Console + SQL Server

Console application to manage a pants store's stock in a **SQL Server** database, written in **C#** with a layered architecture and a login system.
Developed in the Object-Oriented Programming module (UFCD 5413) of the Software Developer programme at **CESAE Digital**.

## Features

- Login with passwords hashed using **scrypt**
- User management: list, create, change password and delete users
- Create, list, search, update and delete products
- Product fields: name, units in stock, price, brand, size, colour and fabric
- Input validation for every field
- Asynchronous database access (`async`/`await`) with parameterised queries

## Architecture

```
Database/      # Connection to SQL Server
Models/        # Pants and User entities
Repositories/  # Data access (CRUD queries)
Services/      # Business logic and login
Validation/    # Input validation
Views/         # Console menus and output
```

## Tech stack

C# · .NET · SQL Server · `Microsoft.Data.SqlClient` · `Scrypt.NET`

## How to run

1. Create the `calcas_db` database in SQL Server.
2. In `Database/F02_DatabaseConnection_Bruna.cs`, set your own SQL Server user and password.
3. In `Services/F10_UtilizadorService_Bruna.cs`, change the default admin password (`ChangeMe123!`).
4. Open the solution in **Visual Studio** and press **F5**.

## Author

**Bruna Gama** – [LinkedIn](https://www.linkedin.com/in/brunamgama)
