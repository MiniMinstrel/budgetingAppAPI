namespace BudgetingAppAPI.Dtos;

public record class ExpensesDto(int Id, string Name, int Amount, DateOnly Date, int CategoryId);