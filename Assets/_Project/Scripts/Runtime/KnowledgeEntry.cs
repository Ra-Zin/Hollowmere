using JetBrains.Annotations;

namespace Hollowmere
{
    public sealed class KnowledgeEntry
    {
        public string Id { get; }
        public string Text { get; }

        public KnowledgeEntry (string id, string text)
        {
            Id = id;
            Text = text;
        }
    }
}