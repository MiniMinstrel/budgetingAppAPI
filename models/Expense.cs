public class Expense
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required int Amount { get; set; }

    public required DateOnly Date { get; set; }
    public int CategoryId { get; set; }
}