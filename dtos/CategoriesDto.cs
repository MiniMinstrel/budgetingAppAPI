namespace BudgetingAppAPI.Dtos;

public record class CategoriesDto(int Id, string Name, int MaxBudget, List<ExpensesDto> Expenses);
