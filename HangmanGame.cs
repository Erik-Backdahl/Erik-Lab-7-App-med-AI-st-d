using System;
using System.Collections.Generic;
using System.Linq;

class HangmanGame
{
    public static void Run()
    {
        Console.Title = "Hangman - Console Game";
        Console.WriteLine("Welcome to Hangman!");

        bool playAgain = true;
        while (playAgain)
        {
            string secret = WordProvider.PickRandom().ToLowerInvariant();
            PlaySingleRound(secret);

            Console.Write("Play again? (y/n): ");
            var key = Console.ReadKey(intercept: true);
            Console.WriteLine(key.KeyChar);
            playAgain = key.KeyChar == 'y' || key.KeyChar == 'Y';
            Console.WriteLine();
        }

        Console.WriteLine("Thanks for playing! Press any key to exit...");
        Console.ReadKey(true);
    }

    static void PlaySingleRound(string secret)
    {
        var guessed = new HashSet<char>();
        var wrongGuesses = new HashSet<char>();
        int maxWrong = HangmanArt.Stages.Length - 1;

        while (true)
        {
            Console.Clear();
            int stage = Math.Min(wrongGuesses.Count, maxWrong);
            Console.WriteLine(HangmanArt.Stages[stage]);
            Console.WriteLine();

            string progress = string.Join(' ', secret.Select(c => guessed.Contains(c) ? c : '_'));
            Console.WriteLine("Word: " + progress);
            Console.WriteLine($"Wrong guesses ({wrongGuesses.Count}/{maxWrong}): {string.Join(' ', wrongGuesses)}");
            Console.WriteLine();

            if (!progress.Contains('_'))
            {
                Console.WriteLine("You win! The word was: " + secret);
                break;
            }

            if (wrongGuesses.Count >= maxWrong)
            {
                Console.WriteLine(HangmanArt.Stages[maxWrong]);
                Console.WriteLine("You lost! The word was: " + secret);
                break;
            }

            Console.Write("Enter a letter: ");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
                continue;

            char ch = input.Trim().ToLowerInvariant()[0];
            if (!char.IsLetter(ch))
            {
                Console.WriteLine("Please enter a valid letter (A-Z). Press any key to continue...");
                Console.ReadKey(true);
                continue;
            }

            if (guessed.Contains(ch) || wrongGuesses.Contains(ch))
            {
                Console.WriteLine($"You've already guessed '{ch}'. Press any key to continue...");
                Console.ReadKey(true);
                continue;
            }

            if (secret.Contains(ch))
            {
                guessed.Add(ch);
            }
            else
            {
                wrongGuesses.Add(ch);
            }
        }

        Console.WriteLine();
    }
}
