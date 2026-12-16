namespace Expenses.API.Models;

public class Expense
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Title { get; set; }
    public string Category { get; set; }
    public int Amount { get; set; }
}