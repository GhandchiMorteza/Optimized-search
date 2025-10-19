using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NameSearchEngine.Algorithms;

namespace NameSearchEngine.Search
{
    /// <summary>
    /// High-performance name search engine using the Aho-Corasick algorithm with parallel processing.
    /// </summary>
    public class NameSearchEngine
    {
        private readonly AhoCorasick _ahoCorasick;
        private readonly List<string> _names;
        private readonly bool _caseInsensitive;
        private readonly int _chunkSize;
        
        public NameSearchEngine(List<string> names, bool caseInsensitive = true, int chunkSizeMB = 10)
        {
            _names = names ?? throw new ArgumentNullException(nameof(names));
            _caseInsensitive = caseInsensitive;
            _chunkSize = chunkSizeMB * 1024 * 1024; // Convert to bytes
            
            _ahoCorasick = new AhoCorasick(caseInsensitive);
            BuildSearchStructure();
        }

        /// <summary>
        /// Builds the Aho-Corasick trie structure with all names.
        /// </summary>
        private void BuildSearchStructure()
        {
            var sw = Stopwatch.StartNew();
            
            // Add all names to the trie in parallel batches
            const int batchSize = 10000;
            var batches = _names.Select((name, index) => new { name, index })
                                .GroupBy(x => x.index / batchSize)
                                .Select(g => g.Select(x => x.name).ToList())
                                .ToList();

            // Process batches sequentially (trie modification needs to be thread-safe)
            foreach (var batch in batches)
            {
                foreach (var name in batch)
                {
                    _ahoCorasick.AddPattern(name);
                }
            }

            // Pre-build failure links to avoid race conditions during parallel search
            // This forces the failure links to be built once before any parallel processing
            _ahoCorasick.Search("dummy");

            sw.Stop();
            Console.WriteLine($"Built search structure for {_names.Count:N0} names in {sw.ElapsedMilliseconds}ms");
        }

        /// <summary>
        /// Searches for all names in the given text file using parallel processing.
        /// </summary>
        public SearchResult SearchInFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            var result = new SearchResult { FilePath = filePath };
            var sw = Stopwatch.StartNew();

            // For large files, use parallel chunk processing
            var fileInfo = new FileInfo(filePath);
            if (fileInfo.Length > _chunkSize)
            {
                result = SearchLargeFileParallel(filePath);
            }
            else
            {
                // For smaller files, process in memory
                var text = File.ReadAllText(filePath);
                var matches = _ahoCorasick.SearchUnique(text);
                result.FoundNames = matches.ToList();
                result.MatchCount = matches.Count;
            }

            sw.Stop();
            result.SearchTime = sw.Elapsed;
            result.TrieStatistics = _ahoCorasick.GetStatistics();

            return result;
        }

        /// <summary>
        /// Processes large files in parallel chunks with overlap to handle names split across chunks.
        /// </summary>
        private SearchResult SearchLargeFileParallel(string filePath)
        {
            var result = new SearchResult { FilePath = filePath };
            var foundNames = new ConcurrentBag<string>();
            var fileLength = new FileInfo(filePath).Length;
            var maxNameLength = _names.Max(n => n.Length);
            var overlap = maxNameLength * 2; // Overlap to catch names split between chunks

            // Calculate chunks
            var chunks = new List<(long start, long length)>();
            for (long start = 0; start < fileLength; start += _chunkSize - overlap)
            {
                var length = Math.Min(_chunkSize, fileLength - start);
                chunks.Add((start, length));
            }

            // Process chunks in parallel
            var parallelOptions = new ParallelOptions
            {
                MaxDegreeOfParallelism = Environment.ProcessorCount
            };

            Parallel.ForEach(chunks, parallelOptions, chunk =>
            {
                var buffer = new byte[chunk.length];
                
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    fs.Position = chunk.start;
                    fs.Read(buffer, 0, (int)chunk.length);
                }

                var text = Encoding.UTF8.GetString(buffer);
                var matches = _ahoCorasick.SearchUnique(text);
                
                foreach (var match in matches)
                {
                    foundNames.Add(match);
                }
            });

            // Remove duplicates
            result.FoundNames = foundNames.Distinct().OrderBy(n => n).ToList();
            result.MatchCount = result.FoundNames.Count;

            return result;
        }

        /// <summary>
        /// Searches for names in a string (useful for testing).
        /// </summary>
        public List<string> SearchInText(string text)
        {
            return _ahoCorasick.SearchUnique(text).ToList();
        }

        /// <summary>
        /// Gets memory usage statistics.
        /// </summary>
        public MemoryStatistics GetMemoryStatistics()
        {
            var stats = new MemoryStatistics();
            
            // Estimate memory usage
            stats.NameListSizeBytes = _names.Sum(n => n.Length * 2 + 24); // Unicode + object overhead
            stats.TrieStatistics = _ahoCorasick.GetStatistics();
            
            // Estimate trie memory (rough approximation)
            stats.EstimatedTrieSizeBytes = stats.TrieStatistics.TotalNodes * 80; // Per node overhead
            stats.TotalEstimatedBytes = stats.NameListSizeBytes + stats.EstimatedTrieSizeBytes;
            
            return stats;
        }
    }

    public class SearchResult
    {
        public string FilePath { get; set; } = string.Empty;
        public List<string> FoundNames { get; set; } = new List<string>();
        public int MatchCount { get; set; }
        public TimeSpan SearchTime { get; set; }
        public AhoCorasick.TrieStatistics? TrieStatistics { get; set; }

        public override string ToString()
        {
            return $"Found {MatchCount:N0} unique names in {SearchTime.TotalMilliseconds:F2}ms";
        }
    }

    public class MemoryStatistics
    {
        public long NameListSizeBytes { get; set; }
        public long EstimatedTrieSizeBytes { get; set; }
        public long TotalEstimatedBytes { get; set; }
        public AhoCorasick.TrieStatistics? TrieStatistics { get; set; }

        public string GetFormattedSize()
        {
            return $"Total: {TotalEstimatedBytes / 1024.0 / 1024.0:F2} MB " +
                   $"(Names: {NameListSizeBytes / 1024.0 / 1024.0:F2} MB, " +
                   $"Trie: {EstimatedTrieSizeBytes / 1024.0 / 1024.0:F2} MB)";
        }
    }
}
