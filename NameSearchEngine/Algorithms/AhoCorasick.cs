using System;
using System.Collections.Generic;
using System.Linq;

namespace NameSearchEngine.Algorithms
{
    /// <summary>
    /// Implementation of the Aho-Corasick algorithm for efficient multiple pattern matching.
    /// This algorithm is optimal for finding multiple patterns in a text with O(n + m + z) complexity,
    /// where n is the text length, m is the total pattern length, and z is the number of matches.
    /// </summary>
    public class AhoCorasick
    {
        private class TrieNode
        {
            public Dictionary<char, TrieNode> Children { get; } = new Dictionary<char, TrieNode>();
            public TrieNode? FailureLink { get; set; }
            public List<int> OutputPatterns { get; } = new List<int>();
            public int Depth { get; set; }
        }

        private readonly TrieNode _root;
        private readonly List<string> _patterns;
        private readonly bool _caseInsensitive;
        private bool _failureLinksBuilt = false;
        private readonly object _buildLock = new object();

        public AhoCorasick(bool caseInsensitive = true)
        {
            _root = new TrieNode { Depth = 0 };
            _patterns = new List<string>();
            _caseInsensitive = caseInsensitive;
        }

        /// <summary>
        /// Adds a pattern to the trie structure.
        /// </summary>
        public void AddPattern(string pattern)
        {
            if (string.IsNullOrEmpty(pattern))
                return;

            var processedPattern = _caseInsensitive ? pattern.ToLowerInvariant() : pattern;
            var patternIndex = _patterns.Count;
            _patterns.Add(pattern); // Store original pattern

            var currentNode = _root;
            foreach (var ch in processedPattern)
            {
                if (!currentNode.Children.ContainsKey(ch))
                {
                    currentNode.Children[ch] = new TrieNode { Depth = currentNode.Depth + 1 };
                }
                currentNode = currentNode.Children[ch];
            }
            currentNode.OutputPatterns.Add(patternIndex);
            _failureLinksBuilt = false;
        }

        /// <summary>
        /// Builds failure links using BFS for efficient backtracking.
        /// </summary>
        private void BuildFailureLinks()
        {
            var queue = new Queue<TrieNode>();
            
            // Initialize failure links for depth 1 nodes
            foreach (var child in _root.Children.Values)
            {
                child.FailureLink = _root;
                queue.Enqueue(child);
            }

            // Build failure links for deeper nodes
            while (queue.Count > 0)
            {
                var currentNode = queue.Dequeue();

                foreach (var kvp in currentNode.Children)
                {
                    var ch = kvp.Key;
                    var childNode = kvp.Value;
                    queue.Enqueue(childNode);

                    // Find failure link
                    var failureNode = currentNode.FailureLink;
                    while (failureNode != null && !failureNode.Children.ContainsKey(ch))
                    {
                        failureNode = failureNode.FailureLink;
                    }

                    childNode.FailureLink = failureNode?.Children.GetValueOrDefault(ch) ?? _root;

                    // Merge output patterns from failure link
                    if (childNode.FailureLink.OutputPatterns.Count > 0)
                    {
                        // Create a new list to avoid concurrent modification issues
                        foreach (var pattern in childNode.FailureLink.OutputPatterns)
                        {
                            if (!childNode.OutputPatterns.Contains(pattern))
                            {
                                childNode.OutputPatterns.Add(pattern);
                            }
                        }
                    }
                }
            }

            _failureLinksBuilt = true;
        }

        /// <summary>
        /// Searches for all patterns in the given text and returns matches.
        /// </summary>
        public List<Match> Search(string text)
        {
            // Thread-safe check and build of failure links
            if (!_failureLinksBuilt)
            {
                lock (_buildLock)
                {
                    // Double-check pattern to ensure only one thread builds
                    if (!_failureLinksBuilt)
                    {
                        BuildFailureLinks();
                    }
                }
            }

            var matches = new List<Match>();
            var processedText = _caseInsensitive ? text.ToLowerInvariant() : text;
            var currentNode = _root;

            for (int i = 0; i < processedText.Length; i++)
            {
                var ch = processedText[i];

                // Follow failure links until we find a match or reach root
                while (currentNode != _root && !currentNode.Children.ContainsKey(ch))
                {
                    currentNode = currentNode.FailureLink!;
                }

                if (currentNode.Children.ContainsKey(ch))
                {
                    currentNode = currentNode.Children[ch];
                }

                // Report all patterns found at this position
                foreach (var patternIndex in currentNode.OutputPatterns)
                {
                    var pattern = _patterns[patternIndex];
                    matches.Add(new Match
                    {
                        Pattern = pattern,
                        StartIndex = i - pattern.Length + 1,
                        EndIndex = i
                    });
                }
            }

            return matches;
        }

        /// <summary>
        /// Searches for unique patterns found in the text.
        /// </summary>
        public HashSet<string> SearchUnique(string text)
        {
            var matches = Search(text);
            return matches.Select(m => m.Pattern).ToHashSet();
        }

        /// <summary>
        /// Gets statistics about the trie structure.
        /// </summary>
        public TrieStatistics GetStatistics()
        {
            var stats = new TrieStatistics();
            var visited = new HashSet<TrieNode>();
            var queue = new Queue<TrieNode>();
            
            queue.Enqueue(_root);
            visited.Add(_root);

            while (queue.Count > 0)
            {
                var node = queue.Dequeue();
                stats.TotalNodes++;
                
                if (node.Depth > stats.MaxDepth)
                    stats.MaxDepth = node.Depth;
                
                if (node.OutputPatterns.Count > 0)
                    stats.PatternNodes++;

                foreach (var child in node.Children.Values)
                {
                    if (!visited.Contains(child))
                    {
                        queue.Enqueue(child);
                        visited.Add(child);
                    }
                }
            }

            stats.TotalPatterns = _patterns.Count;
            stats.AverageDepth = _patterns.Count > 0 ? _patterns.Average(p => p.Length) : 0;
            
            return stats;
        }

        public class Match
        {
            public string Pattern { get; set; } = string.Empty;
            public int StartIndex { get; set; }
            public int EndIndex { get; set; }
        }

        public class TrieStatistics
        {
            public int TotalNodes { get; set; }
            public int TotalPatterns { get; set; }
            public int PatternNodes { get; set; }
            public int MaxDepth { get; set; }
            public double AverageDepth { get; set; }
        }
    }
}
