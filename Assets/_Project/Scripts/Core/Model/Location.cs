using System;
using System.Collections.Generic;

namespace Hollowmere
{
    [Serializable]
    // sealed cause no other class should be able to inherit this class
    public sealed class Location
    {
        public string id = "";
        public string displayName = "";

        // what must hold before the player can enter. Empty means always open
        public List<Precondition> entryPreconditions = new List<Precondition>();

        public Location()
        {
            
        }

        public Location(string id, string displayName)
        {

            this.id = ModelId.Require(id, nameof(id));
            this.displayName = displayName ?? "";
        }
    }
}