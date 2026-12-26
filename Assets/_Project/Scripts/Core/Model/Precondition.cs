using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Hollowmere;

public enum PreconditionType
{
    FactHasValue = 0,   // A story fact must have a certain value
    PlayerKnowsClue = 1 // The player must have discovered a clue
}

[Serializable]
public sealed class Precondition
{
    // what kind of rule this is
    public PreconditionType type;

    public string targetId = "";

    // true = the fact must be true / clue must be known
    // false = the fact ust not be true / the clue must not be known
    public bool requiredValue = true;

    // Blank constructor for JSON loader
    public Precondition(){}

    private Precondition(PreconditionType type, string targetId, bool requiredValue)
    {
        this.type = type;

        // A rule pointing at nothing is useless
        this.targetId = ModelId.Require(targetId, nameof(targetId));

        this.requiredValue = requiredValue;
    }

    public static Precondition Fact(string factId, bool requiredValue = true)
    {
        return new Precondition(PreconditionType.FactHasValue, factId, requiredValue);
    }

    public static Precondition KnowsClue(string clueId, bool requiredValue = true)
    {
        return new Precondition(PreconditionType.PlayerKnowsClue, clueId, requiredValue);
    }
}