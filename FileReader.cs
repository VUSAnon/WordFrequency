using System;
using System.Collections.Generic;
using System.IO;

namespace WordFrequency
{
    /// <summary>
    /// Responsible for scanning a directory and loading text file contents.
    /// </summary>
    public class FileReader
    {
        private readonly string _directoryPath;

        public FileReader(string directoryPath)
        {
            _directoryPath = directoryPath;
        }

        /// <summary>
        /// Returns a dictionary mapping each filename to its full text content.
        /// </summary>
        public Dictionary<string, string> ReadAllTextFiles()
        {
            var result = new Dictionary<string, string>();

            if (!Directory.Exists(_directoryPath))
            {
                Console.WriteLine($"[Error] Directory not found: {_directoryPath}");
                return result;
            }

            string[] files = Directory.GetFiles(_directoryPath, "*.txt");

            if (files.Length == 0)
            {
                Console.WriteLine("[Warning] No .txt files found in the specified directory.");
                return result;
            }

            foreach (string filePath in files)
            {
                try
                {
                    string content = File.ReadAllText(filePath);
                    string fileName = Path.GetFileName(filePath);
                    result[fileName] = content;
                    Console.WriteLine($"[OK] Loaded: {fileName}");
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"[Error] Could not read {Path.GetFileName(filePath)}: {ex.Message}");
                }
            }

            return result;
        }
    }
}
