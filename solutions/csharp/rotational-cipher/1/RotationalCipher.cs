using System;

public static class RotationalCipher
{
    public static string Rotate(string text, int shiftKey)
    {
        char[] result = new char[text.Length];
        int shift = ((shiftKey % 26) + 26) % 26;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (char.IsLetter(c))
            {
                char baseChar = char.IsUpper(c) ? 'A' : 'a';
                result[i] = (char)(baseChar + (c - baseChar + shift) % 26);
            }
            else
            {
                result[i] = c;
            }
        }

        return new string(result);
    }
}