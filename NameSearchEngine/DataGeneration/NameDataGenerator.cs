using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Bogus;

namespace NameSearchEngine.DataGeneration
{
    /// <summary>
    /// Generates test data for the name search engine including first names, last names, and test text.
    /// </summary>
    public class NameDataGenerator
    {
        private readonly Random _random = new Random();
        private readonly Faker _faker = new Faker();

        /// <summary>
        /// Generates a collection of unique first names.
        /// </summary>
        public HashSet<string> GenerateFirstNames(int count = 1000)
        {
            var firstNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            
            // Add real names from Bogus
            int attempts = 0;
            while (firstNames.Count < count / 2 && attempts < count * 2)
            {
                firstNames.Add(_faker.Name.FirstName());
                attempts++;
            }

            // Add synthetic names to ensure we have enough unique entries
            var prefixes = new[] { "Alex", "Sam", "Jordan", "Taylor", "Morgan", "Casey", "Robin", "Jamie", "Drew", "Blake",
                                   "Chris", "Pat", "Lee", "Kim", "Dana", "Avery", "Quinn", "Reese", "Sage", "Sky" };
            var suffixes = new[] { "a", "e", "i", "o", "u", "ie", "ey", "son", "ton", "lyn",
                                   "er", "en", "an", "in", "on", "el", "ar", "or", "is", "us" };
            
            // Generate more varied synthetic names
            while (firstNames.Count < count)
            {
                var name = prefixes[_random.Next(prefixes.Length)] + suffixes[_random.Next(suffixes.Length)];
                
                // Add number suffix if we still need more unique names
                if (!firstNames.Add(name) && firstNames.Count < count)
                {
                    firstNames.Add(name + _random.Next(1, 999));
                }
            }

            return firstNames;
        }

        /// <summary>
        /// Generates a collection of unique last names.
        /// </summary>
        public HashSet<string> GenerateLastNames(int count = 1000)
        {
            var lastNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            
            // Add real names from Bogus
            int attempts = 0;
            while (lastNames.Count < count / 2 && attempts < count * 2)
            {
                lastNames.Add(_faker.Name.LastName());
                attempts++;
            }

            // Add synthetic names
            var prefixes = new[] { "John", "Peter", "David", "Robert", "Michael", "William", "Richard", "Thomas", "Charles", "Daniel",
                                   "James", "Joseph", "George", "Edward", "Henry", "Frank", "Walter", "Albert", "Arthur", "Harry" };
            var suffixes = new[] { "son", "sen", "berg", "stein", "man", "field", "wood", "stone", "worth", "ford",
                                   "ton", "ley", "land", "ham", "shire", "brook", "dale", "hill", "ridge", "view" };
            
            // Generate more varied synthetic names
            while (lastNames.Count < count)
            {
                var name = prefixes[_random.Next(prefixes.Length)] + suffixes[_random.Next(suffixes.Length)];
                
                // Add number suffix if we still need more unique names
                if (!lastNames.Add(name) && lastNames.Count < count)
                {
                    lastNames.Add(name + _random.Next(1, 999));
                }
            }

            return lastNames;
        }

        /// <summary>
        /// Generates a list of full names by combining first and last names.
        /// </summary>
        public List<string> GenerateFullNames(HashSet<string> firstNames, HashSet<string> lastNames, int count = 1_000_000)
        {
            var fullNames = new HashSet<string>(count);
            var firstNamesList = firstNames.ToList();
            var lastNamesList = lastNames.ToList();

            // Generate unique combinations
            foreach (var firstName in firstNamesList)
            {
                foreach (var lastName in lastNamesList)
                {
                    fullNames.Add($"{firstName} {lastName}");
                    if (fullNames.Count >= count)
                    {
                        return fullNames.ToList();
                    }
                }
            }

            // If we need more names, add variations
            while (fullNames.Count < count)
            {
                var firstName = firstNamesList[_random.Next(firstNamesList.Count)];
                var lastName = lastNamesList[_random.Next(lastNamesList.Count)];
                var middle = ((char)('A' + _random.Next(26))).ToString() + ".";
                fullNames.Add($"{firstName} {middle} {lastName}");
            }

            return fullNames.ToList();
        }

        /// <summary>
        /// Generates a large text file containing some of the names mixed with random text.
        /// </summary>
        public void GenerateLargeTextFile(string filePath, List<string> namesToInclude, int fileSizeMB = 50)
        {
            const int bytesPerMB = 1024 * 1024;
            var targetSize = fileSizeMB * bytesPerMB;
            var currentSize = 0L;

            using var writer = new StreamWriter(filePath, false, Encoding.UTF8);
            
            // Shuffle names and select a subset to include
            var selectedNames = namesToInclude.OrderBy(x => _random.Next()).Take(10000).ToList();
            var nameIndex = 0;

            while (currentSize < targetSize)
            {
                // Generate paragraphs with occasional names
                var paragraph = _faker.Lorem.Paragraphs(_random.Next(3, 7));
                
                // Insert names at random positions
                if (nameIndex < selectedNames.Count && _random.NextDouble() < 0.3)
                {
                    var nameCount = _random.Next(1, 5);
                    for (int i = 0; i < nameCount && nameIndex < selectedNames.Count; i++)
                    {
                        paragraph += $" {selectedNames[nameIndex++]} ";
                    }
                }

                // Add news-style content
                if (_random.NextDouble() < 0.2)
                {
                    var newsContent = GenerateNewsContent(selectedNames, ref nameIndex);
                    paragraph += "\n\n" + newsContent;
                }

                writer.WriteLine(paragraph);
                writer.WriteLine();
                
                currentSize = writer.BaseStream.Position;
            }
        }

        private string GenerateNewsContent(List<string> names, ref int nameIndex)
        {
            var templates = new[]
            {
                "In a recent interview, {0} discussed the importance of technology innovation.",
                "The conference was attended by {0}, {1}, and many other industry leaders.",
                "{0} announced a new partnership with {1} to develop cutting-edge solutions.",
                "According to {0}, the market is expected to grow significantly this year.",
                "The award ceremony honored {0} for outstanding contributions to the field."
            };

            var template = templates[_random.Next(templates.Length)];
            var nameCount = template.Count(c => c == '{');
            var selectedNames = new List<string>();

            for (int i = 0; i < nameCount && nameIndex < names.Count; i++)
            {
                selectedNames.Add(names[nameIndex++]);
            }

            // Fill any missing names with random ones
            while (selectedNames.Count < nameCount)
            {
                selectedNames.Add(_faker.Name.FullName());
            }

            return string.Format(template, selectedNames.ToArray());
        }

        /// <summary>
        /// Saves names to a file for later use.
        /// </summary>
        public void SaveNamesToFile(List<string> names, string filePath)
        {
            File.WriteAllLines(filePath, names);
        }

        /// <summary>
        /// Loads names from a file.
        /// </summary>
        public List<string> LoadNamesFromFile(string filePath)
        {
            return File.ReadAllLines(filePath).ToList();
        }
    }
}
