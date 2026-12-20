using System;
using System.Collections.Generic;

namespace Hollowmere
{
    // 'sealed' so that no other classes can inherit from it as it has a very specific job
    public sealed class PlayerKnowledge
    {
        // stores the actual text data in the order it was found
        private readonly List<KnowledgeEntry> entries = new List<KnowledgeEntry>();

        // it checks duplicates instantly
        private readonly HashSet<String> knownIds = new HashSet<string>(StringComparer.Ordinal);

        // lets the other script read the list but not change it
        public IReadOnlyList<KnowledgeEntry> Entries => entries;

        // Returns how many items are in the list
        public int Count => entries.Count;

        public bool TryDiscover(string id, string text)
        {
            // check if id is empty, null or just spaces
            if (string.IsNullOrWhiteSpace(id))
            {
                // Crash the game on purpose to show a clear error
                throw new ArgumentException(
                    // 'nameof(id)' automatically gets the variable name as text
                    // prevents typos if you rename the variable later
                    nameof(id)
                );
            }

            // Tries to add ID to HashSet
            if (!knownIds.Add(id))
            {
                return false;
            }

            // Add new clue to the list
            entries.Add(
                // prevent the game from crashing on null errors
                new KnowledgeEntry(id, text ?? string.Empty)
            );

            return true;
        }

        // Checks if the player knows a specific clue
        public bool Knows(string id)
        {
            // first check if id is empty and if not empty, chekc if HashSet has it
            return !string.IsNullOrWhiteSpace(id) && knownIds.Contains(id);
        }
    }
}