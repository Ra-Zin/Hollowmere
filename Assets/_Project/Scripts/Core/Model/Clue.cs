using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Hollowmere
{
    [Serializable]
    public sealed class Clue
    {
        public string id = "";
        
        // what the journal shows once the player finds it
        public string journalText = "";

        public string locationId = "";

        // list of fact ids
        public List<string> supportedFactIds = new List<string>();

        public Clue(){ }

        public Clue(string id, string journalText, string locationId)
        {
            this.id = ModelId.Require(id, nameof(id));
            this.journalText = journalText ?? "";
            this.locationId = ModelId.Require(locationId, nameof(locationId));
        }
    }
}