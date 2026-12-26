using System;
using System.Collections.Generic;

namespace Hollowmere
{
    [Serializable]
    public sealed class StoryTruth
    {
        // the same seed must always give the same story
        public int seed;

        // story slots. Empty string means 'not used'
        public string culpritId = "";
        public bool isSupernatural; // real creature or human
        public string weaknessId = "";
        public string originId = "";
        public string lairLocationId = "";
        public string helperId = "";
        public string twistId = "";

        // Everything the story is made of. Objects point to each other by id.
        public List<Character> characters = new List<Character>();
        public List<Location> locations = new List<Location>();
        public List<StoryFact> facts = new List<StoryFact>();
        public List<Clue> clues = new List<Clue>();

        // MUST be in the order they happened, oldest first
        public List<StoryEvent> events = new List<StoryEvent>();

        // what the player can do. order does not matter.
        public List<StoryAction> actions = new List<StoryAction>();

        public StoryTruth() {}

        public StoryTruth (int seed, string culpritId)
        {
            this.seed = seed;
            this.culpritId = ModelId.Require(culpritId, nameof(culpritId));
        }
    }
}