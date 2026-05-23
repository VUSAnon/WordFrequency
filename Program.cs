using System;
using System.Collections.Generic;

namespace WordFrequency
{
    /// <summary>
    /// Entry point. Supports Version 1 (basic count) and Version 2 (with word trimming).
    /// 
    /// Usage:
    ///   V1: WordFrequency.exe <directory>
    ///   V2: WordFrequency.exe <directory> <N> <M>
    ///       N = minimum word length to trigger trimming
    ///       M = number of characters to remove from the end
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("       Word Frequency Counter");
            Console.WriteLine("========================================\n");

            // --- Argument parsing ---
            string directory;
            bool v2Mode = false;
            int n = 0, m = 0;

            if (args.Length == 0)
            {
                Console.Write("Enter directory path: ");
                directory = Console.ReadLine()?.Trim() ?? ".";
            }
            else if (args.Length == 1)
            {
                directory = args[0];
            }
            else if (args.Length == 3)
            {
                directory = args[0];
                if (!int.TryParse(args[1], out n) || !int.TryParse(args[2], out m) || n < 1 || m < 1)
                {
                    Console.WriteLine("[Error] N and M must be positive integers.");
                    return;
                }
                v2Mode = true;
            }
            else
            {
                Console.WriteLine("Usage:");
                Console.WriteLine("  V1: WordFrequency.exe <directory>");
                Console.WriteLine("  V2: WordFrequency.exe <directory> <N> <M>");
                return;
            }

            Console.WriteLine($"Mode    : {(v2Mode ? $"Version 2 (N={n}, M={m})" : "Version 1")}");
            Console.WriteLine($"Folder  : {directory}\n");

            // --- Read files ---
            var reader    = new FileReader(directory);
            var fileData  = reader.ReadAllTextFiles();

            if (fileData.Count == 0)
            {
                Console.WriteLine("\nNo files to process. Exiting.");
                return;
            }

            // --- Process and count ---
            TextProcessor processor = v2Mode
                ? new TextProcessor(n, m)
                : new TextProcessor();

            var counter = new WordCounter();

            foreach (KeyValuePair<string, string> file in fileData)
            {
                List<string> words = processor.GetWords(file.Value);
                counter.AddWords(words);
            }

            // --- Display results ---
            Dictionary<string, int> results = counter.GetSortedResults();

            Console.WriteLine("\n----------------------------------------");
            Console.WriteLine($"  Total files processed : {fileData.Count}");
            Console.WriteLine($"  Total words counted   : {counter.TotalWordCount}");
            Console.WriteLine($"  Unique words          : {counter.TotalUniqueWords}");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"\n{"WORD",-25} {"FREQUENCY",10}");
            Console.WriteLine(new string('-', 37));

            foreach (KeyValuePair<string, int> entry in results)
            {
                Console.WriteLine($"{entry.Key,-25} {entry.Value,10}");
            }

            Console.WriteLine("\n[Done] Press any key to exit.");
            Console.ReadKey();
        }
    }
}
