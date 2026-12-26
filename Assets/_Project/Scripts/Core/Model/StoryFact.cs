using System;

namespace Hollowmere
{

    // One true/false statement about the world
    // Precondtion reads the fact and Effect changes them
    [Serializable]
    public sealed class StoryFact
    {

        public string id = "";
        public string description = "";

        // the value before any story event has happened.
        // the live values during play lives in WorldState, not here
        public bool initialValue;

        // empty constructor for JSON loading
        public StoryFact() {}

        // most facts starts false, so false is the default
        public StoryFact (string id, string description, bool initialValue = false)
        {
            this.id = ModelId.Require(id, nameof(id));
            this.description = description ?? "";
            this.initialValue = initialValue;
        }
        
    }
}