namespace TodoConsole.Todo;

public static class InputParser
{
    public static (string Command, string Argument) ParseCommand(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return (string.Empty, string.Empty);

        string trimmed = input.Trim();
        int spaceIndex = trimmed.IndexOf(' ');

        if (spaceIndex == -1)
            return (trimmed.ToLowerInvariant(), string.Empty);

        string command = trimmed[..spaceIndex].ToLowerInvariant();
        string argument = trimmed[(spaceIndex + 1)..].Trim();

        return (command, argument);
    }
    
    public static bool TryParseIdAndText(string argument, out int id, out string text)
    {
        id = 0;
        text = string.Empty;

        if (string.IsNullOrWhiteSpace(argument))
            return false;
        
        string[] parts = argument.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length < 2)
            return false;
        
        if (!int.TryParse(parts[0], out id) || id <= 0)
            return false;

        text = parts[1].Trim();
        return !string.IsNullOrWhiteSpace(text);
    }
}