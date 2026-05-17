using BudgetingAppAPI.Dtos;
using System.Collections.Generic;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<CategoriesDto> categories = [
  new (
    1, 
    "Food", 
    500, 
    new List<ExpensesDto>
    {
      new (1, "Groceries", 150, DateOnly.FromDateTime(DateTime.Now), 1),
      new (2, "Dining Out", 100, DateOnly.FromDateTime(DateTime.Now), 1)
    }   
  ),
    new (
        2, 
        "Entertainment", 
        300, 
        new List<ExpensesDto>
        {
        new (3, "Movies", 50, DateOnly.FromDateTime(DateTime.Now), 2),
        new (4, "Concerts", 100, DateOnly.FromDateTime(DateTime.Now), 2)
        }   
    ),
    new (
        3, 
        "Transportation", 
        200, 
        new List<ExpensesDto>
        {
        new (5, "Gas", 60, DateOnly.FromDateTime(DateTime.Now), 3),
        new (6, "Public Transit", 40, DateOnly.FromDateTime(DateTime.Now), 3)
        }   
    )  
];

app.MapGet("/", () => categories);

app.MapGet("/categories/{id}", (int id) => 
    categories.FirstOrDefault(c => c.Id == id) is CategoriesDto category
        ? Results.Ok(category)
        : Results.NotFound()
);

app.Run();
