# Bean Scene Reservation System — EF Core Project

ICTPRG555 — Implement ORM Framework for Data Persistence
Bean Scene Reservation System — Bit by Byte Development Pty Ltd

## Project Structure

```
BeanSceneORM/
├── BeanSceneORM.csproj
├── Program.cs                  <- demonstrates all required ORM operations
├── Models/
│   ├── Sitting.cs
│   ├── Guest.cs
│   ├── User.cs
│   ├── Area.cs
│   ├── RestaurantTable.cs
│   └── Reservation.cs
└── Data/
    └── BeanSceneContext.cs      <- DbContext with Fluent API mappings
```

## Prerequisites

- .NET 8 SDK installed
- SQL Server (Express, Developer, or LocalDB)

## Setup Instructions

1. Open `Data/BeanSceneContext.cs` and update the connection string in
   `OnConfiguring` to match your own SQL Server instance name.

2. Restore the NuGet packages:
   ```
   dotnet restore
   ```

3. Run the project. The first run will automatically create the database
   and schema using `context.Database.EnsureCreated()` in `Program.cs`
   (Code-First approach):
   ```
   dotnet run
   ```

## What Program.cs Demonstrates

- **Test 1** — Instantiating and persisting a single object (one Guest)
- **Test 2** — Instantiating and persisting a collection of objects (multiple Guests in one operation)
- **Test 3** — Retrieving objects with eager loading (Include) of related Guest, Sitting, and Tables
- **Test 4** — Updating an object and persisting the change (reservation status)
- **Test 5** — Deleting an object
- **Test 6** — Transaction commit (successful) and rollback (on constraint violation)
- **Test 7** — Error handling for invalid data (CHECK constraint violations caught via DbUpdateException)
- **Test 8** — Concurrency conflict handling (DbUpdateConcurrencyException using a RowVersion token)

Each test prints PASS or FAIL to the console. Take a screenshot of the full
console output after running `dotnet run` as evidence for submission.

## Notes

- The `Table` database table is mapped to a C# class named `RestaurantTable`
  to avoid clashing with the C# `Table` naming used by EF Core attributes.
- The many-to-many relationship between `Reservation` and `RestaurantTable`
  is resolved through the `ReservationTable` join table, configured in
  `BeanSceneContext.OnModelCreating` using `UsingEntity`.
- Optimistic concurrency is implemented using a `[Timestamp]` `RowVersion`
  byte array property on the `Reservation` entity.
