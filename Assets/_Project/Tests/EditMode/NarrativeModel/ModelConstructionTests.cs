using System;
using NUnit.Framework;

namespace Hollowmere.Tests
{
    public class ModelConstructionTests
    {
        [Test]
        public void Character_KeepsItsValues_AndStartsWithEmptyLists()
        {
            Character character = new Character("suspect.elder", "Village Elder", CharacterRole.Suspect);

            Assert.AreEqual("suspect.elder", character.id);
            Assert.AreEqual("Village Elder", character.displayName);
            Assert.AreEqual(CharacterRole.Suspect, character.role);
            Assert.IsEmpty(character.knownFactIds);
            Assert.IsEmpty(character.witnessedEventIds);
        }

        // TestCase runs the same test once for each value
        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void EmptyIds_AreRejected(string badId)
        {
            Assert.Throws<ArgumentException>(() => new Character(badId, "Name", CharacterRole.Suspect));
            Assert.Throws<ArgumentException>(() => new Location(badId, "Name"));
            Assert.Throws<ArgumentException>(() => new StoryFact(badId, "Text"));
            Assert.Throws<ArgumentException>(() => new Clue(badId, "Text", "location.chapel"));
            Assert.Throws<ArgumentException>(() => new Clue("clue.a", "Text", badId));
            Assert.Throws<ArgumentException>(() => new StoryEvent(badId, "Text", "location.chapel"));
            Assert.Throws<ArgumentException>(() => new StoryEvent("event.a", "Text", badId));
            Assert.Throws<ArgumentException>(() => new StoryAction(badId, "Text", "location.chapel"));
            Assert.Throws<ArgumentException>(() => new StoryAction("action.a", "Text", badId));
            Assert.Throws<ArgumentException>(() => new StoryTruth(1, badId));
            Assert.Throws<ArgumentException>(() => Precondition.Fact(badId));
            Assert.Throws<ArgumentException>(() => Precondition.KnowsClue(badId));
            Assert.Throws<ArgumentException>(() => Effect.SetFact(badId));
            Assert.Throws<ArgumentException>(() => Effect.DiscoverClue(badId));
        }

        [Test]
        public void Preconditions_StoreTypeTargetAndValue()
        {
            Precondition fact = Precondition.Fact("fact.door_locked", false);
            Precondition clue = Precondition.KnowsClue("clue.key");

            Assert.AreEqual(PreconditionType.FactHasValue, fact.type);
            Assert.AreEqual("fact.door_locked", fact.targetId);
            Assert.IsFalse(fact.requiredValue);

            Assert.AreEqual(PreconditionType.PlayerKnowsClue, clue.type);
            Assert.AreEqual("clue.key", clue.targetId);
            Assert.IsTrue(clue.requiredValue);
        }

        [Test]
        public void Effects_StoreTypeTargetAndValue()
        {
            Effect fact = Effect.SetFact("fact.door_locked", false);
            Effect clue = Effect.DiscoverClue("clue.key");

            Assert.AreEqual(EffectType.SetFact, fact.type);
            Assert.AreEqual("fact.door_locked", fact.targetId);
            Assert.IsFalse(fact.newValue);

            Assert.AreEqual(EffectType.DiscoverClue, clue.type);
            Assert.AreEqual("clue.key", clue.targetId);
        }

        [Test]
        public void TwoStories_DoNotShareLists()
        {
            StoryTruth first = new StoryTruth(1, "suspect.elder");
            StoryTruth second = new StoryTruth(2, "suspect.priest");

            first.clues.Add(new Clue("clue.a", "Text", "location.chapel"));

            Assert.AreEqual(1, first.clues.Count);
            Assert.AreEqual(0, second.clues.Count);
        }
    }
}
