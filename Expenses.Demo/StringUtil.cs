namespace Expenses.Demo;

public static class StringUtil
{
    public static string AddQuestionMark(this string input, string additional)
    {
        return input + "?"+additional;
    }
}