using BudgetingAppAPI.Dtos;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:3000") // Replace with your frontend URL
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddControllers();

var app = builder.Build();

app.UseCors("AllowFrontend");

Random rand = new Random();

List<CategoriesDto> categories = [
  new (
    rand.Next(), 
    "Food", 
    500, 
    new List<ExpensesDto>
    {
      new (rand.Next(), "Groceries", 50, DateOnly.FromDateTime(DateTime.Now), 1),
      new (rand.Next(), "Dining Out", 25, DateOnly.FromDateTime(DateTime.Now), 1)
    }   
  ),
    new (
        rand.Next(), 
        "Entertainment", 
        300, 
        new List<ExpensesDto>
        {
        new (rand.Next(), "Movies", 50, DateOnly.FromDateTime(DateTime.Now), 2),
        new (rand.Next(), "Concerts", 100, DateOnly.FromDateTime(DateTime.Now), 2)
        }   
    ),
    new (
        rand.Next(), 
        "Transportation", 
        110, 
        new List<ExpensesDto>
        {
        new (rand.Next(), "Gas", 60, DateOnly.FromDateTime(DateTime.Now), 3),
        new (rand.Next(), "Public Transit", 40, DateOnly.FromDateTime(DateTime.Now), 3)
        }   
    )  
];

app.MapGet("/categories", () => categories);

app.MapGet("/categories/{id}", (int id) => 
    categories.FirstOrDefault(c => c.Id == id) is CategoriesDto category
        ? Results.Ok(category)
        : Results.NotFound()
);

app.MapGet("/categories/{id}/expenses", (int id) => 
    categories.FirstOrDefault(c => c.Id == id) is CategoriesDto category
        ? Results.Ok(category.Expenses)
        : Results.NotFound()
);

app.MapPost("/categories", (CreateCategoryDto newCategory) =>
{
    // Not sustainable, due to the fact that if we delete a category, we could have duplicate IDs. 
    // In a real application, we would use a database to handle this.
    var category = new CategoriesDto(
        rand.Next(), 
        newCategory.Name, 
        newCategory.MaxBudget, 
        new List<ExpensesDto>()
    );
    categories.Add(category);
    return Results.Created($"/categories/{category.Id}", category);
});

app.MapPost("/categories/{id}/expenses", (int id, CreateExpenseDto newExpense) =>
{
    var category = categories.FirstOrDefault(c => c.Id == id);
    if (category is null)
    {
        return Results.NotFound();
    }

    var expense = new ExpensesDto(
        rand.Next(), 
        newExpense.Name, 
        newExpense.Amount, 
        newExpense.Date, 
        id
    );
    category.Expenses.Add(expense);
    return Results.Created($"/categories/{id}/expenses/{expense.Id}", expense);
});

app.MapPut("/categories/{id}", (int id, CreateCategoryDto updatedCategory) =>
{
    var index = categories.FindIndex(c => c.Id == id);
    if (index == -1)
    {
        return Results.NotFound();
    }

    var existingCategory = categories[index];
    categories[index] = new CategoriesDto(
        existingCategory.Id,
        updatedCategory.Name,
        updatedCategory.MaxBudget,
        existingCategory.Expenses
    );

    return Results.NoContent();
});

app.MapPut("/categories/{id}/expenses/{expenseId}", (int id, int expenseId, UpdateExpenseDto updatedExpense) =>
{
    var category = categories.FirstOrDefault(c => c.Id == id);
    if (category is null)
    {
        return Results.NotFound();
    }

    var expenseIndex = category.Expenses.FindIndex(e => e.Id == expenseId);
    if (expenseIndex == -1)
    {
        return Results.NotFound();
    }

    var existingExpense = category.Expenses[expenseIndex];
    category.Expenses[expenseIndex] = new ExpensesDto(
        existingExpense.Id,
        updatedExpense.Name,
        updatedExpense.Amount,
        updatedExpense.Date,
        id
    );

    return Results.NoContent();
});

app.MapDelete("/categories/{id}", (int id) =>
{
    var index = categories.FindIndex(c => c.Id == id);
    if (index == -1)
    {
        return Results.NotFound();
    }

    categories.RemoveAt(index);
    return Results.NoContent();
});

app.MapDelete("/categories/{id}/expenses/{expenseId}", (int id, int expenseId) =>
{
    var category = categories.FirstOrDefault(c => c.Id == id);
    if (category is null)
    {
        return Results.NotFound();
    }

    var expenseIndex = category.Expenses.FindIndex(e => e.Id == expenseId);
    if (expenseIndex == -1)
    {
        return Results.NotFound();
    }

    category.Expenses.RemoveAt(expenseIndex);
    return Results.NoContent();
});

app.Run();
