using System;
using System.Collections.Generic;

namespace WordFrequency
{
    /// <summary>
    /// Responsible for cleaning and splitting raw text into processable words.
    /// Version 2: optionally trims the last M characters from words longer than N.
    /// </summary>
    public class TextProcessor
    {
        private readonly int _minLengthForTrim; // N
        private readonly int _charsToRemove;    // M
        private readonly bool _v2Enabled;

        // Version 1 constructor
        public TextProcessor()
        {
            _v2Enabled = false;
        }

        // Version 2 constructor
        public TextProcessor(int minLengthForTrim, int charsToRemove)
        {
            _v2Enabled = true;
            _minLengthForTrim = minLengthForTrim;
            _charsToRemove = charsToRemove;
        }

        // Characters treated as word separators
        private static readonly char[] Delimiters = new char[]
        {
            ' ', '\t', '\n', '\r',
            '.', ',', ';', ':', '!', '?',
            '"', '\'', '(', ')', '[', ']', '{', '}',
            '-', '_', '/', '\\', '@', '#', '%', '&', '*', '+', '=', '<', '>'
        };

        /// <summary>
        /// Splits the given text into clean, lowercase words.
        /// Applies V2 trimming if enabled.
        /// </summary>
        public List<string> GetWords(string text)
        {
            var words = new List<string>();

            string[] tokens = text.Split(Delimiters, StringSplitOptions.RemoveEmptyEntries);

            foreach (string token in tokens)
            {
                string word = token.ToLower().Trim();

                // Skip empty or purely numeric tokens
                if (string.IsNullOrEmpty(word))
                    continue;

                // Version 2: trim last M characters if word length > N
                if (_v2Enabled && word.Length > _minLengthForTrim)
                {
                    int trimCount = Math.Min(_charsToRemove, word.Length - 1);
                    word = word.Substring(0, word.Length - trimCount);
                }

                if (!string.IsNullOrEmpty(word))
                    words.Add(word);
            }

            return words;
        }
    }
}
