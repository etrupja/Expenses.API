using Expenses.Demo;

string title = "Example Demo";
int amount = 20;
string category = "Transportation";

DateTime date = DateTime.Now;
DateTime dateUtc = DateTime.UtcNow;

Console.WriteLine($"Title: {title}");
Console.WriteLine($"Amount: {amount}");
Console.WriteLine($"Category: {category}");
Console.WriteLine($"Date: {date.AddDays(-2).AddHours(2).AddMinutes(2)}");
Console.WriteLine($"Date (UTC): {dateUtc}");

Console.WriteLine("------------------------------");
string demo = "Epoka University";
Console.WriteLine(demo);
string demoUpperCase = demo.ToUpper();
Console.WriteLine(demoUpperCase);

var demoWithQuestionMark = demo.AddQuestionMark("!");
Console.WriteLine(demoWithQuestionMark);

Console.WriteLine("------------------------------");
var expense1 = new Expense();
expense1.Title = "Expense 1";
expense1.Amount = 20;
expense1.Category = "Transportation";
expense1.Date = DateTime.Now;

var expense2 = new Expense("Expense 2", 30, "Entertainment", DateTime.Now);

List<Expense> allExpenses = new List<Expense>();
allExpenses.Add(expense1);
allExpenses.Add(expense2);

foreach (var expense in allExpenses)
{
    Console.WriteLine($"Title: {expense.Title} - Amount: {expense.Amount}");
}