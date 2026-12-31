using System.Globalization;

namespace CSharpBasics.Utils;

public static class StringTools
{
    public static string Truncate(string value, int maxLength = 10, string suffix = "...")
    {
        if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
            return value;

        return value[..maxLength] + suffix;
    }

    public static bool TryParseAge(string input, out int age)
    {
        if (int.TryParse(input, out age) && age is >= 0 and <= 120)
        {
            return true;
        }
        
        age = 0;
        return false;    
    }

    public static int Sum(params int[] numbers)
    {
        int total = 0;
        foreach (int number in numbers)
        {
            total += number;
        }
        return total;
    }
    
    public static string Format(decimal amount) => amount.ToString("F2", CultureInfo.InvariantCulture);
    
    public static string Format(decimal amount, string currency) => $"{Format(amount)} {currency}";
}