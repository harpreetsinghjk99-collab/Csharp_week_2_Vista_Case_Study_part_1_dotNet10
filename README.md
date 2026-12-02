# Vista Trainers Case Study — Part 1

A .NET 10 console application for the Week 2 Vista Trainers exercise. It builds the initial training database using Entity Framework Core 10 and SQLite. The console program lists the seeded categories and trainers.

## Run locally

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). From the repository root, run:

```sh
dotnet tool restore
dotnet build Vista.slnx
dotnet ef database update --project Vista.App
dotnet run --project Vista.App
```

In Visual Studio 2026, open `Vista.slnx` and set `Vista.App` as the startup project. Select `Vista.App` as the default project in Package Manager Console and run `Update-Database` before starting the application.

The app prints the database path. SQLite uses `vista.trainers.net10.db` in your Documents folder, or the local application data folder if the operating system reports no Documents folder.

## Explore the model

- `Category` and `Trainer` have a many-to-many relationship through `TrainerCategory`. Its composite key is `(TrainerId, CategoryCode)`. SQLite restricts deletion of a trainer or category while an assignment references it.
- Each `Session` belongs to a trainer and can have a nullable booking reference.
- `TrainersDbContext` contains the relationship configuration and seed data. The initial migration creates and seeds 5 categories, 4 trainers, 7 trainer-category assignments, and 36 sessions.

Use a SQLite browser to inspect the tables. After changing the model or seed data, add and apply a migration to update the existing database.

```sh
dotnet ef migrations add DescribeYourChange --project Vista.App --output-dir Data/Migrations
dotnet ef database update --project Vista.App
```
