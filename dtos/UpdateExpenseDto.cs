namespace BudgetingAppAPI.Dtos;

public record class UpdateExpenseDto(string Name, int Amount, DateOnly Date);