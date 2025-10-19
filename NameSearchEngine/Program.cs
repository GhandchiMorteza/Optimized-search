using System;
using System.Diagnostics;
using System.IO;
using BenchmarkDotNet.Running;
using NameSearchEngine.Benchmarks;
using NameSearchEngine.DataGeneration;
using NameSearchEngine.Search;
using NameSearchEngine.Tests;

namespace NameSearchEngine
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Name Search Engine ===\n");

            if (args.Length > 0)
            {
                if (args[0] == "benchmark")
                {
                    Console.WriteLine("Running benchmarks...");
                    BenchmarkRunner.Run<SearchBenchmarks>();
                    return;
                }
                else if (args[0] == "test")
                {
                    Console.WriteLine("Running unit tests...");
                    AhoCorasickTests.RunAllTests();
                    return;
                }
            }

            // Set up data directory
            var dataPath = Path.Combine(Directory.GetCurrentDirectory(), "TestData");
            Directory.CreateDirectory(dataPath);

            var generator = new NameDataGenerator();
            var namesFile = Path.Combine(dataPath, "names.txt");
            var testTextFile = Path.Combine(dataPath, "test_text.txt");

            // Step 1: Generate or load names
            Console.WriteLine("Step 1: Preparing name data...");
            Console.Write("  Generating first names... ");
            var firstNames = generator.GenerateFirstNames(1000);
            Console.WriteLine($"Done! ({firstNames.Count:N0} names)");
            
            Console.Write("  Generating last names... ");
            var lastNames = generator.GenerateLastNames(1000);
            Console.WriteLine($"Done! ({lastNames.Count:N0} names)");

            Console.Write("  Combining to create full names... ");
            var names = generator.GenerateFullNames(firstNames, lastNames, 1_000_000);
            Console.WriteLine($"Done! ({names.Count:N0} names)");

            // Save names for reference
            generator.SaveNamesToFile(names, namesFile);
            Console.WriteLine($"Saved names to: {namesFile}");

            // Step 2: Generate test text
            if (!File.Exists(testTextFile))
            {
                Console.WriteLine("\nStep 2: Generating test text file (50MB)...");
                var sw = Stopwatch.StartNew();
                generator.GenerateLargeTextFile(testTextFile, names, 50);
                sw.Stop();
                Console.WriteLine($"Generated test file in {sw.ElapsedMilliseconds:N0}ms");
            }
            else
            {
                Console.WriteLine($"\nStep 2: Using existing test file: {testTextFile}");
            }

            // Step 3: Initialize search engine
            Console.WriteLine("\nStep 3: Initializing search engine...");
            var initSw = Stopwatch.StartNew();
            var searchEngine = new Search.NameSearchEngine(names);
            initSw.Stop();
            Console.WriteLine($"Search engine initialized in {initSw.ElapsedMilliseconds:N0}ms");

            // Display memory statistics
            var memStats = searchEngine.GetMemoryStatistics();
            Console.WriteLine($"\nMemory Statistics:");
            Console.WriteLine($"  {memStats.GetFormattedSize()}");
            Console.WriteLine($"  Trie nodes: {memStats.TrieStatistics?.TotalNodes:N0}");
            Console.WriteLine($"  Max depth: {memStats.TrieStatistics?.MaxDepth}");

            // Step 4: Perform search
            Console.WriteLine("\nStep 4: Searching for names in text file...");
            var searchSw = Stopwatch.StartNew();
            var result = searchEngine.SearchInFile(testTextFile);
            searchSw.Stop();

            // Display results
            Console.WriteLine($"\n=== SEARCH RESULTS ===");
            Console.WriteLine($"File size: {new FileInfo(testTextFile).Length / 1024.0 / 1024.0:F2} MB");
            Console.WriteLine($"Search time: {result.SearchTime.TotalMilliseconds:F2}ms");
            Console.WriteLine($"Names found: {result.MatchCount:N0}");
            Console.WriteLine($"Throughput: {new FileInfo(testTextFile).Length / result.SearchTime.TotalSeconds / 1024.0 / 1024.0:F2} MB/s");

            // Show sample results
            if (result.FoundNames.Count > 0)
            {
                Console.WriteLine($"\nSample of found names (first 20):");
                foreach (var name in result.FoundNames.Take(20))
                {
                    Console.WriteLine($"  - {name}");
                }
                if (result.FoundNames.Count > 20)
                {
                    Console.WriteLine($"  ... and {result.FoundNames.Count - 20} more");
                }
            }

            // Run detailed performance analysis
            Console.WriteLine("\nPress any key to run detailed performance analysis...");
            Console.ReadKey();
            PerformanceAnalyzer.RunDetailedAnalysis(dataPath);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
