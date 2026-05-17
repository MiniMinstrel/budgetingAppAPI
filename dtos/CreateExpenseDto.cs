namespace BudgetingAppAPI.Dtos;

public record class CreateExpenseDto(string Name, int Amount, DateOnly Date, int CategoryId);