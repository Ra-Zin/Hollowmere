namespace Hollowmere.Tests
{
    // A tiny made-up story that uses every model class once.
    // It is only test data. It is not your fixed mystery from branch 6.
    public static class SampleStory
    {
        public static StoryTruth Create()
        {
            StoryTruth story = new StoryTruth(1234, "suspect.healer")
            {
                isSupernatural = true,
                weaknessId = "weakness.bell",
                originId = "origin.drowned_sailor",
                lairLocationId = "location.crypt",
                helperId = "suspect.priest",
                twistId = "twist.false_legend"
            };

            // Locations: the chapel is open, the crypt is locked
            story.locations.Add(new Location("location.chapel", "Chapel"));

            Location crypt = new Location("location.crypt", "Crypt");
            crypt.entryPreconditions.Add(Precondition.KnowsClue("clue.torn_record"));
            story.locations.Add(crypt);

            // Facts
            story.facts.Add(new StoryFact("fact.healer_has_poison", "The healer has poison.", true));
            story.facts.Add(new StoryFact("fact.victim_dead", "The victim is dead."));
            story.facts.Add(new StoryFact("fact.bell_rope_repaired", "The bell rope is repaired."));
            story.facts.Add(new StoryFact("fact.creature_stunned", "The creature is stunned."));

            // Characters
            Character healer = new Character("suspect.healer", "Healer", CharacterRole.Suspect)
            {
                goal = "Keep the poisoning hidden.",
                secret = "Killed the victim.",
                dayLocationId = "location.chapel",
                nightLocationId = "location.crypt"
            };
            healer.knownFactIds.Add("fact.healer_has_poison");
            story.characters.Add(healer);

            Character priest = new Character("suspect.priest", "Priest", CharacterRole.Suspect);
            priest.witnessedEventIds.Add("event.murder");
            story.characters.Add(priest);

            // What happened before the player arrived
            StoryEvent murder = new StoryEvent("event.murder", "The healer poisoned the victim.", "location.chapel");
            murder.participantIds.Add("suspect.healer");
            murder.preconditions.Add(Precondition.Fact("fact.healer_has_poison"));
            murder.effects.Add(Effect.SetFact("fact.victim_dead"));
            story.events.Add(murder);

            // A clue, and the action that finds it
            Clue record = new Clue("clue.torn_record", "A page torn from the chapel records.", "location.chapel");
            record.supportedFactIds.Add("fact.healer_has_poison");
            story.clues.Add(record);

            StoryAction search = new StoryAction("action.search_records", "Search the records chest.", "location.chapel");
            search.effects.Add(Effect.DiscoverClue("clue.torn_record"));
            story.actions.Add(search);

            // The RingBell example from section 3.3.3 of the proposal
            StoryAction ringBell = new StoryAction("action.ring_bell", "Ring the chapel bell.", "location.chapel");
            ringBell.preconditions.Add(Precondition.Fact("fact.bell_rope_repaired"));
            ringBell.preconditions.Add(Precondition.Fact("fact.creature_stunned", false));
            ringBell.effects.Add(Effect.SetFact("fact.creature_stunned"));
            story.actions.Add(ringBell);

            return story;
        }
    }
}
