using System;

namespace Hollowmere
{
    public enum EffectType
    {
        SetFact = 0,       // changes the system truth
        DiscoverClue = 1   // changes what the player knows, not the truth
    }

    // change that take place when an event or action happens
    [Serializable]
    public sealed class Effect
    {
        public EffectType type;

        // a fact id or clueid depending on 'type'
        public string targetId = "";

        // only used by SetFact. A discovered clue is never un-discovered
        public bool newValue = true;

        public Effect() {}

        private Effect (EffectType type, string targetId, bool newValue = true)
        {
            this.type = type;
            this.targetId = ModelId.Require(targetId, nameof(targetId));
            this.newValue = newValue;
        }

        // can set a fact to true of false
        public static Effect SetFact(string factId, bool newValue = true)
        {
            return new Effect(EffectType.SetFact, factId, newValue);
        }

        // no bool parameter hre. You cannot not know a clue
        public static Effect DiscoverClue(string clueId)
        {
            return new Effect(EffectType.DiscoverClue, clueId, true);
        }
    }
}