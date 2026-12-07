namespace Capstone.ThoughtsLog.Domain.Entities;

public sealed class TaxonomyNode
{
    public Guid Id { get; }
    public string Label { get; }
    public int Level { get; }                      // 0 root, 1 category, 2 sub-category, 3 sub-sub ...
    public TaxonomyNode? Parent { get; private set; }
    public ReadOnlyMemory<float> Embedding { get; } // computed at creation

    private readonly Dictionary<string, TaxonomyNode> _childrenByLabel
        = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<TaxonomyNode> Children => _childrenByLabel.Values;

    public TaxonomyNode(string label, int level, ReadOnlyMemory<float> embedding)
        => (Label, Level, Embedding) = (label, level, embedding);

    public bool TryGetChild(string normalizedLabel, out TaxonomyNode node)
    {
        ArgumentException.ThrowIfNullOrEmpty(normalizedLabel, nameof(normalizedLabel));

        return _childrenByLabel.TryGetValue(normalizedLabel, out node!);
    }

    public TaxonomyNode AddChild(string label, ReadOnlyMemory<float> embedding)
    {
        ArgumentException.ThrowIfNullOrEmpty(label, nameof(label));

        var node = new TaxonomyNode(label, Level + 1, embedding) { Parent = this };
        _childrenByLabel[Normalize(label)] = node;
        return node;
    }

    private static string Normalize(string s)
        => s.Trim().ToLowerInvariant();
}