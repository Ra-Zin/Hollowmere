using System;
using System.Collections.Generic;

namespace Hollowmere
{
    // Something the player can do eg: open a door
    // Allowed only when every preconditions holds
    [Serializable]
    public sealed class StoryAction
    {
        public string id = "";
        public string description = "";

        // the player must be at this location to do it
        public string locationId = "";

        // which characters were involved
        public List<string> participantsId = new List<string>();

        // can i do this ?
        public List<Precondition> preconditions = new List<Precondition>();

        // what changes when i do it ?
        public List<Effect> effects = new List<Effect>();

        public StoryAction() {}

        public StoryAction (string id, string description, string locationId)
        {
            this.id = ModelId.Require(id, nameof(id));
            this.description = description ?? "";

            this.locationId = ModelId.Require(locationId, nameof(locationId));
        }
    }
}