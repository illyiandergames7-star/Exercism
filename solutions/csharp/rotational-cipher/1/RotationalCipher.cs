using System;
using System.Linq;

public static class RotationalCipher
{
    public static string Rotate(string text, int shiftKey)
    {
        char RotateChar(char c)
        {
            if (!char.IsLetter(c))
            {
                return c;
            }

            char offset = char.IsUpper(c) ? 'A' : 'a';
            return (char)((c - offset + shiftKey) % 26 + offset);
        }

        return new string(text.Select(RotateChar).ToArray());
    }
}
