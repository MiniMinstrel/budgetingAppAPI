public class Category
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required int MaxBudget { get; set; }

    public Expense[] Expenses { get; set; } = Array.Empty<Expense>();
}