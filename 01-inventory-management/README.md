# Inventory Management System

A C# console application for managing an in-memory product inventory, developed during the Microsoft Full-Stack Developer Professional Certificate on Coursera.

## Features

- Add products with a name, price, and quantity.
- View the inventory.
- Find products by name and update stock quantities.
- Remove products and validate numeric input.

## Technologies

C#, .NET 10, collections, console I/O.

## Run

Install the .NET 10 SDK, then run from this directory:

```bash
dotnet run --project InventoryManagement.csproj
```

Data is stored in memory and resets when the program exits. Duplicate product names are not prevented. This is a learning exercise, not a production inventory system.
