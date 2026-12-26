using System;
using System.Collections.Generic;

namespace Hollowmere
{
    public enum CharacterRole
    {
        Investigator = 0,
        Suspect = 1,
        MinorVillager = 2
    }

    [Serializable]
    public sealed class Character
    {
        public string id = "";
        public string displayName = "";
        public CharacterRole role;

        // what they want and what they are hiding
        public string goal = "";
        public string secret = "";

        // StoryFact Ids they know when they story starts
        public List<string> knownFactIds = new List<string>();

        // StoryEvent ids they saw happen
        public List<string> witnessedEventIds = new List<string>();

        // simple day/night schedule
        public string dayLocationId = "";
        public string nightLocationId = "";

        public Character() {}

        public Character (string id, string displayName, CharacterRole role)
        {
            this.id = ModelId.Require(id, nameof(id));
            this.displayName = displayName ?? "";
            this.role = role;
        }
    }
}