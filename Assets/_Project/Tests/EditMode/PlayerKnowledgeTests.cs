using System;
using System.Xml.Serialization;
using NUnit.Framework;

namespace Hollowmere.Tests
{
    public class PlayerKnowledgeTests
    {
        [Test]
        public void NewKnowledge_StartsEmpty()
        {
            PlayerKnowledge knowledge = new PlayerKnowledge();

            Assert.AreEqual(0, knowledge.Count);
            Assert.AreEqual(0, knowledge.Entries.Count);
        }

        [Test]
        public void TryDiscover_NewFact_AddsKnowledge()
        {
            PlayerKnowledge knowledge = new PlayerKnowledge();

            bool added = knowledge.TryDiscover(
                "clue.footprint",
                "A muddy footprint was found near the mill."
            );

            Assert.IsTrue(added);
            Assert.IsTrue(knowledge.Knows("clue.footprint"));
            Assert.AreEqual(1, knowledge.Count);
            Assert.AreEqual(
                "A muddy footprint was found near the mill.",
                knowledge.Entries[0].Text
            );
        }

        [Test]
        public void TryDiscover_Duplicate_DoesNotDuplicateOrOverwrite()
        {
            PlayerKnowledge knowledge = new PlayerKnowledge();

            knowledge.TryDiscover("clue.footprint", "Original text");

            bool addedAgain = knowledge.TryDiscover(
                "clue.footprint",
                "Replacement text"
            );

            Assert.IsFalse(addedAgain);
            Assert.AreEqual(1, knowledge.Count);
            Assert.AreEqual("Original text", knowledge.Entries[0].Text);
        }

        [Test]
        public void Knows_UsesExactCaseSensitiveIds()
        {
            PlayerKnowledge knowledge = new PlayerKnowledge();

            knowledge.TryDiscover("clue.footprint", "Footprint text");

            Assert.IsTrue(knowledge.Knows("clue.footprint"));
            Assert.IsFalse(knowledge.Knows("CLUE.FOOTPRINT"));
        }

        [Test]
        public void TryDiscover_InvalidId_ThrowsArgumentException()
        {
            PlayerKnowledge knowledge = new PlayerKnowledge();

            Assert.Throws<ArgumentException>(() =>
            {
                knowledge.TryDiscover(" ", "Some text");
            });
        }

        [Test]
        public void Entries_PreserveDiscoveryOrder()
        {
            PlayerKnowledge knowledge = new PlayerKnowledge();

            knowledge.TryDiscover("clue.first", "First");
            knowledge.TryDiscover("clue.second", "Second");
            knowledge.TryDiscover("clue.third", "Third");

            Assert.AreEqual("clue.first", knowledge.Entries[0].Id);
            Assert.AreEqual("clue.second", knowledge.Entries[1].Id);
            Assert.AreEqual("clue.third", knowledge.Entries[2].Id);
        }

        [Test]
        public void SeparateInstances_DoNotShareKnowledge()
        {
            PlayerKnowledge firstPlayer = new PlayerKnowledge();
            PlayerKnowledge secondPlayer = new PlayerKnowledge();

            firstPlayer.TryDiscover("clue.secret", "A secret");

            Assert.IsTrue(firstPlayer.Knows("clue.secret"));
            Assert.IsFalse(secondPlayer.Knows("clue.secret"));
            Assert.AreEqual(0, secondPlayer.Count);
        }

    }
}