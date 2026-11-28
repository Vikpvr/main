using System;

public static class Bob
{
    public static string Response(string statement)
    {
        if (string.IsNullOrWhiteSpace(statement))
        {
            return "Fine. Be that way!";
        }

        string trimmed = statement.Trim();
        bool isQuestion = trimmed.EndsWith("?");
        bool hasLetters = false;
        bool hasLowercase = false;
        bool hasUppercase = false;

        foreach (char c in trimmed)
        {
            if (char.IsLetter(c))
            {
                hasLetters = true;
                if (char.IsLower(c)) hasLowercase = true;
                if (char.IsUpper(c)) hasUppercase = true;
            }
        }

        bool isYelling = hasLetters && hasUppercase && !hasLowercase;

        if (isYelling && isQuestion)
        {
            return "Calm down, I know what I'm doing!";
        }
        if (isYelling)
        {
            return "Whoa, chill out!";
        }
        if (isQuestion)
        {
            return "Sure.";
        }

        return "Whatever.";
    }
}