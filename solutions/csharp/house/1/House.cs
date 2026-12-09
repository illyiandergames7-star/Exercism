using System;
using System.Collections.Generic;
using System.Linq;

public static class House
{
    private static readonly (string Subject, string Verb)[] Parts =
    {
        ("house that Jack built.", ""),
        ("malt", "lay in"),
        ("rat", "ate"),
        ("cat", "killed"),
        ("dog", "worried"),
        ("cow with the crumpled horn", "tossed"),
        ("maiden all forlorn", "milked"),
        ("man all tattered and torn", "kissed"),
        ("priest all shaven and shorn", "married"),
        ("rooster that crowed in the morn", "woke"),
        ("farmer sowing his corn", "kept"),
        ("horse and the hound and the horn", "belonged to")
    };

    public static string Recite(int verseNumber)
    {
        var lines = new List<string> { $"This is the {Parts[verseNumber - 1].Subject}" };

        for (int i = verseNumber - 1; i > 0; i--)
        {
            lines.Add($"that {Parts[i].Verb} the {Parts[i - 1].Subject}");
        }

        return string.Join(" ", lines);
    }

    public static string Recite(int startVerse, int endVerse) =>
        string.Join("\n", Enumerable.Range(startVerse, endVerse - startVerse + 1).Select(v => Recite(v)));
}
