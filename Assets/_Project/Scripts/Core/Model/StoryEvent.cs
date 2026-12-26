// Something that already happened BEFORE the player arrived, e.g. the murder.
// The player cannot trigger it, only find out about it.
using System;
using System.Collections.Generic;

namespace Hollowmere
{
    [Serializable]
    public sealed class StoryEvent
    {
        public string id = "";
        public string description = "";
        public string locationId = "";

        // Character ids of everyone who took part.
        // Witnesses are NOT stored here. They live on the Character
        // as witnessedEventIds, so the same information is not kept in two places.
        public List<string> participantIds = new List<string>();

        // What had to be true for this to happen, and what it changed.
        public List<Precondition> preconditions = new List<Precondition>();
        public List<Effect> effects = new List<Effect>();

        public StoryEvent() { }

        public StoryEvent(string id, string description, string locationId)
        {
            this.id = ModelId.Require(id, nameof(id));
            this.description = description ?? "";
            this.locationId = ModelId.Require(locationId, nameof(locationId));
        }
    }
    
}