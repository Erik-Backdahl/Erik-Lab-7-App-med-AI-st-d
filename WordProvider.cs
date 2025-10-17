using System;
using System.Collections.Generic;

static class WordProvider
{
    static readonly string[] DefaultWords = new[]
    {
        "hangman", "computer", "programming", "csharp", "developer",
        "keyboard", "internet", "framework", "application", "variable",
        "function", "database", "repository", "algorithm", "interface"
    };

    static Random rng = new Random();

    public static string PickRandom(IList<string>? list = null)
    {
        var source = list == null || list.Count == 0 ? DefaultWords : list;
        return source[rng.Next(source.Count)];
    }
}
