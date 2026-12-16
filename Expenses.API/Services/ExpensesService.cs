using Expenses.API.Models;

namespace Expenses.API.Services;

public static class ExpensesService
{
    public static List<Expense> FakeDb = new List<Expense>()
    {
        new Expense()
        {
            Id = 1,
            Date = DateTime.Now,
            Title = "Lunch",
            Category = "Food",
            Amount = 15
        },
        new Expense()
        {
            Id = 2,
            Date = DateTime.Now,
            Title = "Taxi",
            Category = "Transportation",
            Amount = 30
        }
    };
    
    public static List<Expense> GetAll()
    {
        // todo: load them from the database
        return FakeDb;
    }

    public static Expense? GetById(int id)
    {
        return FakeDb.FirstOrDefault(n => n.Id == id);
    } 
}