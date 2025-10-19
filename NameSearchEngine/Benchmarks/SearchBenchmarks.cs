using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using NameSearchEngine.Algorithms;
using NameSearchEngine.DataGeneration;
using NameSearchEngine.Search;

namespace NameSearchEngine.Benchmarks
{
    /// <summary>
    /// Comprehensive benchmarks comparing different search approaches.
    /// </summary>
    [MemoryDiagnoser]
    [SimpleJob(warmupCount: 3, iterationCount: 5)]
    public class SearchBenchmarks
    {
        private string _testText = string.Empty;
        private List<string> _names = new List<string>();
        private NameSearchEngine.Search.NameSearchEngine? _searchEngine;
        private HashSet<string>? _nameHashSet;
        private List<Regex>? _regexPatterns;

        [GlobalSetup]
        public void Setup()
        {
            // Generate test data
            var generator = new NameDataGenerator();
            var firstNames = generator.GenerateFirstNames(100);
            var lastNames = generator.GenerateLastNames(100);
            _names = generator.GenerateFullNames(firstNames, lastNames, 10000);
            
            // Create test text with some names
            _testText = string.Join(" ", Enumerable.Range(0, 1000)
                .Select(i => i % 10 == 0 ? _names[i % _names.Count] : "Lorem ipsum dolor sit amet"));

            // Initialize search methods
            _searchEngine = new NameSearchEngine.Search.NameSearchEngine(_names);
            _nameHashSet = new HashSet<string>(_names, StringComparer.OrdinalIgnoreCase);
            _regexPatterns = _names.Select(n => new Regex(Regex.Escape(n), RegexOptions.IgnoreCase | RegexOptions.Compiled)).ToList();
        }

        [Benchmark(Baseline = true)]
        public int AhoCorasickSearch()
        {
            return _searchEngine!.SearchInText(_testText).Count;
        }

        [Benchmark]
        public int NaiveContainsSearch()
        {
            var found = 0;
            foreach (var name in _names)
            {
                if (_testText.Contains(name, StringComparison.OrdinalIgnoreCase))
                    found++;
            }
            return found;
        }

        [Benchmark]
        public int RegexSearch()
        {
            var found = 0;
            foreach (var regex in _regexPatterns!)
            {
                if (regex.IsMatch(_testText))
                    found++;
            }
            return found;
        }
    }

    /// <summary>
    /// Performance analyzer for detailed metrics.
    /// </summary>
    public class PerformanceAnalyzer
    {
        public static void RunDetailedAnalysis(string testDataPath)
        {
            Console.WriteLine("\n=== PERFORMANCE ANALYSIS ===\n");

            // Load test data
            var generator = new NameDataGenerator();
            var namesPath = Path.Combine(testDataPath, "names.txt");
            var textPath = Path.Combine(testDataPath, "test_text.txt");

            List<string> names;
            if (File.Exists(namesPath))
            {
                names = generator.LoadNamesFromFile(namesPath);
            }
            else
            {
                Console.WriteLine("Generating test names...");
                var firstNames = generator.GenerateFirstNames(1000);
                var lastNames = generator.GenerateLastNames(1000);
                names = generator.GenerateFullNames(firstNames, lastNames, 1_000_000);
                generator.SaveNamesToFile(names, namesPath);
            }

            if (!File.Exists(textPath))
            {
                Console.WriteLine("Generating test text file...");
                generator.GenerateLargeTextFile(textPath, names, 50);
            }

            // Initialize search engine
            Console.WriteLine($"\nInitializing search engine with {names.Count:N0} names...");
            var initSw = Stopwatch.StartNew();
            var searchEngine = new NameSearchEngine.Search.NameSearchEngine(names);
            initSw.Stop();
            Console.WriteLine($"Initialization time: {initSw.ElapsedMilliseconds:N0}ms");

            // Get memory statistics
            var memStats = searchEngine.GetMemoryStatistics();
            Console.WriteLine($"\nMemory usage: {memStats.GetFormattedSize()}");
            Console.WriteLine($"Trie nodes: {memStats.TrieStatistics?.TotalNodes:N0}");
            Console.WriteLine($"Max depth: {memStats.TrieStatistics?.MaxDepth}");
            Console.WriteLine($"Average pattern length: {memStats.TrieStatistics?.AverageDepth:F2}");

            // Perform search
            Console.WriteLine($"\nSearching in file: {textPath}");
            var fileInfo = new FileInfo(textPath);
            Console.WriteLine($"File size: {fileInfo.Length / 1024.0 / 1024.0:F2} MB");

            var result = searchEngine.SearchInFile(textPath);
            
            Console.WriteLine($"\nSearch completed in: {result.SearchTime.TotalMilliseconds:F2}ms");
            Console.WriteLine($"Names found: {result.MatchCount:N0}");
            Console.WriteLine($"Search throughput: {fileInfo.Length / result.SearchTime.TotalSeconds / 1024.0 / 1024.0:F2} MB/s");

            // Show sample results
            if (result.FoundNames.Count > 0)
            {
                Console.WriteLine($"\nSample of found names (first 10):");
                foreach (var name in result.FoundNames.Take(10))
                {
                    Console.WriteLine($"  - {name}");
                }
            }

            // Complexity analysis
            Console.WriteLine("\n=== COMPLEXITY ANALYSIS ===");
            Console.WriteLine("Time Complexity: O(n + m + z)");
            Console.WriteLine($"  n = text length = {fileInfo.Length:N0} characters");
            Console.WriteLine($"  m = total pattern length = ~{names.Sum(n => n.Length):N0} characters");
            Console.WriteLine($"  z = number of matches = {result.MatchCount:N0}");
            Console.WriteLine("\nSpace Complexity: O(m * σ)");
            Console.WriteLine($"  m = total pattern length");
            Console.WriteLine($"  σ = alphabet size (26 letters + space + special chars)");
        }
    }
}
