using Vista.App.Data;

using var trainerDbContext = new TrainersDbContext();
Console.WriteLine($"Database: {trainerDbContext.DbPath}");
Console.WriteLine();

if (!File.Exists(trainerDbContext.DbPath))
{
    Console.Error.WriteLine("Create the database first with dotnet ef database update --project Vista.App.");
    return 1;
}

ListCategories(trainerDbContext);
ListTrainers(trainerDbContext);
return 0;

static void ListCategories(TrainersDbContext dbContext)
{
    var categoryList = dbContext.Categories.OrderBy(category => category.CategoryCode).ToList();
    Console.WriteLine("Category List\n");

    foreach (var category in categoryList)
    {
        Console.WriteLine($"{category.CategoryCode} {category.CategoryName}");
    }

    Console.WriteLine();
}

static void ListTrainers(TrainersDbContext dbContext)
{
    var trainerList = dbContext.Trainers.OrderBy(trainer => trainer.TrainerId).ToList();
    Console.WriteLine("Trainer List\n");

    foreach (var trainer in trainerList)
    {
        Console.WriteLine($"{trainer.TrainerId} {trainer.Name}");
    }
}
