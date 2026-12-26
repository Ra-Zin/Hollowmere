using NUnit.Framework;
using UnityEngine;

namespace Hollowmere.Tests
{
    // "Round trip" means: object -> JSON text -> new object. Nothing should be lost.
    // JsonUtility is Unity's. Only the tests use it, the models do not need Unity.
    public class ModelSerialisationTests
    {
        private StoryTruth original;
        private string json;
        private StoryTruth loaded;

        // runs before every test in this class
        [SetUp]
        public void SaveAndLoadSampleStory()
        {
            original = SampleStory.Create();
            json = JsonUtility.ToJson(original);
            loaded = JsonUtility.FromJson<StoryTruth>(json);
        }

        [Test]
        public void RoundTrip_GivesANewObjectWithTheSameJson()
        {
            Assert.AreNotSame(original, loaded);
            Assert.AreEqual(json, JsonUtility.ToJson(loaded));
        }

        // The test above cannot notice a field that is missing from BOTH texts,
        // so the tests below check the real values.
        [Test]
        public void RoundTrip_KeepsStorySlots()
        {
            Assert.AreEqual(1234, loaded.seed);
            Assert.AreEqual("suspect.healer", loaded.culpritId);
            Assert.IsTrue(loaded.isSupernatural);
            Assert.AreEqual("weakness.bell", loaded.weaknessId);
            Assert.AreEqual("origin.drowned_sailor", loaded.originId);
            Assert.AreEqual("location.crypt", loaded.lairLocationId);
            Assert.AreEqual("suspect.priest", loaded.helperId);
            Assert.AreEqual("twist.false_legend", loaded.twistId);
        }

        [Test]
        public void RoundTrip_KeepsCharacters()
        {
            Assert.AreEqual(2, loaded.characters.Count);

            Character healer = loaded.characters[0];
            Assert.AreEqual("suspect.healer", healer.id);
            Assert.AreEqual("Healer", healer.displayName);
            Assert.AreEqual(CharacterRole.Suspect, healer.role);
            Assert.AreEqual("Keep the poisoning hidden.", healer.goal);
            Assert.AreEqual("Killed the victim.", healer.secret);
            Assert.AreEqual("location.chapel", healer.dayLocationId);
            Assert.AreEqual("location.crypt", healer.nightLocationId);
            CollectionAssert.AreEqual(new[] { "fact.healer_has_poison" }, healer.knownFactIds);
            CollectionAssert.AreEqual(new[] { "event.murder" }, loaded.characters[1].witnessedEventIds);
        }

        [Test]
        public void RoundTrip_KeepsLocationsFactsAndClues()
        {
            Assert.AreEqual(2, loaded.locations.Count);
            Location crypt = loaded.locations[1];
            Assert.AreEqual("location.crypt", crypt.id);
            Assert.AreEqual("Crypt", crypt.displayName);
            Assert.AreEqual(1, crypt.entryPreconditions.Count);
            Assert.AreEqual(PreconditionType.PlayerKnowsClue, crypt.entryPreconditions[0].type);
            Assert.AreEqual("clue.torn_record", crypt.entryPreconditions[0].targetId);

            Assert.AreEqual(4, loaded.facts.Count);
            Assert.AreEqual("fact.healer_has_poison", loaded.facts[0].id);
            Assert.AreEqual("The healer has poison.", loaded.facts[0].description);
            Assert.IsTrue(loaded.facts[0].initialValue);
            Assert.IsFalse(loaded.facts[1].initialValue);

            Assert.AreEqual(1, loaded.clues.Count);
            Clue clue = loaded.clues[0];
            Assert.AreEqual("clue.torn_record", clue.id);
            Assert.AreEqual("A page torn from the chapel records.", clue.journalText);
            Assert.AreEqual("location.chapel", clue.locationId);
            CollectionAssert.AreEqual(new[] { "fact.healer_has_poison" }, clue.supportedFactIds);
        }

        [Test]
        public void RoundTrip_KeepsEventsAndActions()
        {
            Assert.AreEqual(1, loaded.events.Count);
            StoryEvent murder = loaded.events[0];
            Assert.AreEqual("event.murder", murder.id);
            Assert.AreEqual("The healer poisoned the victim.", murder.description);
            Assert.AreEqual("location.chapel", murder.locationId);
            CollectionAssert.AreEqual(new[] { "suspect.healer" }, murder.participantIds);
            Assert.AreEqual("fact.healer_has_poison", murder.preconditions[0].targetId);
            Assert.AreEqual("fact.victim_dead", murder.effects[0].targetId);

            Assert.AreEqual(2, loaded.actions.Count);
            Assert.AreEqual(EffectType.DiscoverClue, loaded.actions[0].effects[0].type);

            StoryAction ringBell = loaded.actions[1];
            Assert.AreEqual("action.ring_bell", ringBell.id);
            Assert.AreEqual("Ring the chapel bell.", ringBell.description);
            Assert.AreEqual("location.chapel", ringBell.locationId);
            Assert.AreEqual(2, ringBell.preconditions.Count);
            Assert.IsTrue(ringBell.preconditions[0].requiredValue);
            Assert.IsFalse(ringBell.preconditions[1].requiredValue);
            Assert.AreEqual(EffectType.SetFact, ringBell.effects[0].type);
            Assert.AreEqual("fact.creature_stunned", ringBell.effects[0].targetId);
            Assert.IsTrue(ringBell.effects[0].newValue);
        }

        [Test]
        public void RoundTrip_KeepsEmptyLists()
        {
            // the chapel has no entry preconditions, so the list must be empty and not null
            Assert.IsNotNull(loaded.locations[0].entryPreconditions);
            Assert.IsEmpty(loaded.locations[0].entryPreconditions);
        }
    }
}
