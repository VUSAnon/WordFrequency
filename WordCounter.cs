using System;
using System.Collections.Generic;
using System.Linq;

namespace WordFrequency
{
    /// <summary>
    /// Responsible for counting word frequencies using a Dictionary.
    /// </summary>
    public class WordCounter
    {
        private Dictionary<string, int> _counts;

        public WordCounter()
        {
            _counts = new Dictionary<string, int>();
        }

        /// <summary>
        /// Adds a list of words to the frequency dictionary.
        /// </summary>
        public void AddWords(List<string> words)
        {
            foreach (string word in words)
            {
                if (_counts.ContainsKey(word))
                    _counts[word]++;
                else
                    _counts[word] = 1;
            }
        }

        /// <summary>
        /// Returns the frequency dictionary sorted by count (descending).
        /// </summary>
        public Dictionary<string, int> GetSortedResults()
        {
            return _counts
                .OrderByDescending(entry => entry.Value)
                .ThenBy(entry => entry.Key)
                .ToDictionary(entry => entry.Key, entry => entry.Value);
        }

        /// <summary>
        /// Resets all counts (useful when processing files separately).
        /// </summary>
        public void Reset()
        {
            _counts.Clear();
        }

        public int TotalUniqueWords => _counts.Count;
        public int TotalWordCount => _counts.Values.Sum();
    }
}
