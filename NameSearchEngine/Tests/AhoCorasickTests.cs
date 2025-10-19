using System;
using System.Collections.Generic;
using System.Linq;
using NameSearchEngine.Algorithms;

namespace NameSearchEngine.Tests
{
    /// <summary>
    /// Unit tests for the Aho-Corasick algorithm implementation.
    /// </summary>
    public class AhoCorasickTests
    {
        public static void RunAllTests()
        {
            Console.WriteLine("\n=== Running Aho-Corasick Tests ===\n");
            
            TestBasicMatching();
            TestOverlappingPatterns();
            TestCaseSensitivity();
            TestEmptyPatterns();
            TestLargeScale();
            TestSpecialCharacters();
            
            Console.WriteLine("\nAll tests passed! ✓");
        }

        private static void TestBasicMatching()
        {
            Console.Write("Testing basic pattern matching... ");
            
            var ac = new AhoCorasick();
            ac.AddPattern("John Smith");
            ac.AddPattern("Jane Doe");
            ac.AddPattern("Bob Johnson");

            var text = "Yesterday, John Smith met Jane Doe at the conference.";
            var matches = ac.SearchUnique(text);

            AssertEquals(2, matches.Count, "Should find 2 unique names");
            AssertContains(matches, "John Smith");
            AssertContains(matches, "Jane Doe");
            
            Console.WriteLine("PASSED");
        }

        private static void TestOverlappingPatterns()
        {
            Console.Write("Testing overlapping patterns... ");
            
            var ac = new AhoCorasick();
            ac.AddPattern("John");
            ac.AddPattern("John Smith");
            ac.AddPattern("Smith");

            var text = "John Smith was here.";
            var matches = ac.Search(text);

            AssertEquals(3, matches.Count, "Should find all overlapping patterns");
            
            Console.WriteLine("PASSED");
        }

        private static void TestCaseSensitivity()
        {
            Console.Write("Testing case sensitivity... ");
            
            // Case insensitive (default)
            var acInsensitive = new AhoCorasick(caseInsensitive: true);
            acInsensitive.AddPattern("John Smith");
            
            var matches1 = acInsensitive.SearchUnique("JOHN SMITH is here");
            AssertEquals(1, matches1.Count, "Should match case-insensitively");

            // Case sensitive
            var acSensitive = new AhoCorasick(caseInsensitive: false);
            acSensitive.AddPattern("John Smith");
            
            var matches2 = acSensitive.SearchUnique("JOHN SMITH is here");
            AssertEquals(0, matches2.Count, "Should not match with different case");
            
            var matches3 = acSensitive.SearchUnique("John Smith is here");
            AssertEquals(1, matches3.Count, "Should match with exact case");
            
            Console.WriteLine("PASSED");
        }

        private static void TestEmptyPatterns()
        {
            Console.Write("Testing empty patterns handling... ");
            
            var ac = new AhoCorasick();
            ac.AddPattern("");
            ac.AddPattern("John Smith");
            ac.AddPattern(null!);

            var text = "John Smith was here.";
            var matches = ac.SearchUnique(text);

            AssertEquals(1, matches.Count, "Should only find non-empty pattern");
            AssertContains(matches, "John Smith");
            
            Console.WriteLine("PASSED");
        }

        private static void TestLargeScale()
        {
            Console.Write("Testing large-scale performance... ");
            
            var ac = new AhoCorasick();
            var patterns = new List<string>();
            
            // Add 10,000 patterns
            for (int i = 0; i < 10000; i++)
            {
                var pattern = $"Name{i} Surname{i % 100}";
                patterns.Add(pattern);
                ac.AddPattern(pattern);
            }

            // Create text with some of these patterns
            var text = string.Join(" ", patterns.Take(100).Select(p => $"Found {p} in the list."));
            
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var matches = ac.SearchUnique(text);
            sw.Stop();

            AssertEquals(100, matches.Count, "Should find all 100 included patterns");
            Assert(sw.ElapsedMilliseconds < 100, $"Search should be fast (took {sw.ElapsedMilliseconds}ms)");
            
            Console.WriteLine($"PASSED (search took {sw.ElapsedMilliseconds}ms)");
        }

        private static void TestSpecialCharacters()
        {
            Console.Write("Testing special characters... ");
            
            var ac = new AhoCorasick();
            ac.AddPattern("O'Brien");
            ac.AddPattern("Mary-Jane");
            ac.AddPattern("José García");
            ac.AddPattern("李明"); // Chinese characters

            var text = "O'Brien and Mary-Jane met José García and 李明.";
            var matches = ac.SearchUnique(text);

            AssertEquals(4, matches.Count, "Should find all names with special characters");
            
            Console.WriteLine("PASSED");
        }

        // Helper assertion methods
        private static void AssertEquals<T>(T expected, T actual, string message = "")
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
            {
                throw new Exception($"Assertion failed: Expected {expected}, but got {actual}. {message}");
            }
        }

        private static void Assert(bool condition, string message = "")
        {
            if (!condition)
            {
                throw new Exception($"Assertion failed. {message}");
            }
        }

        private static void AssertContains<T>(IEnumerable<T> collection, T item)
        {
            if (!collection.Contains(item))
            {
                throw new Exception($"Collection does not contain expected item: {item}");
            }
        }
    }
}
