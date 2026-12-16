namespace Expenses.Demo;

public class Expense
{
    public Expense(){}

    public Expense(string title,
        int amount,
        string category,
        DateTime date)
    {
        Title = title;
        Amount = amount;
        Category = category;
        Date = date;
    }
    
    public string Title { get; set; }
    public int Amount { get; set; }
    public string Category { get; set; }
    public DateTime Date { get; set; }
}