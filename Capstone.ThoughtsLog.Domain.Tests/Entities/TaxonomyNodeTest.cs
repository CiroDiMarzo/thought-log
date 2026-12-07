using Capstone.ThoughtsLog.Domain.Entities;

namespace Capstone.ThoughtsLog.Domain.Tests.Entities;

public class TaxonomyNodeTest
{

    [Fact]
    public void AddChild_WithCorrectArgument_ReturnsChild()
    {
        // Given
        TaxonomyNode root = new TaxonomyNode("root", 0, ReadOnlyMemory<float>.Empty);
        // When
        string label = "label";
        var child = root.AddChild(label, ReadOnlyMemory<float>.Empty);
        // Then
        Assert.NotNull(child);
        Assert.Same(root, child.Parent);
        Assert.Equal(label, child.Label);
    }

    [Fact]
    public void AddChild_WithNullArgument_Throws()
    {
        // Given
        TaxonomyNode root = new TaxonomyNode("root", 0, ReadOnlyMemory<float>.Empty);
        // When, Then
        Assert.Throws<ArgumentNullException>(() => root.AddChild(null!, ReadOnlyMemory<float>.Empty));
    }

    [Fact]
    public void AddChild_WithEmptyArgument_Throws()
    {
        // Given
        TaxonomyNode root = new TaxonomyNode("root", 0, ReadOnlyMemory<float>.Empty);
        // When, Then
        Assert.Throws<ArgumentException>(() => root.AddChild(string.Empty, ReadOnlyMemory<float>.Empty));
    }

    [Fact]
    public void TryGetChild_WithNullArgument_Throws()
    {
        // Given
        TaxonomyNode root = new TaxonomyNode("root", 0, ReadOnlyMemory<float>.Empty);
        TaxonomyNode child;
        // When, Then
        Assert.Throws<ArgumentNullException>(() => root.TryGetChild(null!, out child));
    }

    [Fact]
    public void TryGetChild_WithEmptyArgument_Throws()
    {
        // Given
        TaxonomyNode root = new TaxonomyNode("root", 0, ReadOnlyMemory<float>.Empty);
        TaxonomyNode child;
        // When, Then
        Assert.Throws<ArgumentException>(() => root.TryGetChild(string.Empty, out child));
    }

    [Fact]
    public void TryGetChild_WithCorrectArgument_ReturnsChild()
    {
        // Given
        TaxonomyNode root = new TaxonomyNode("root", 0, ReadOnlyMemory<float>.Empty);
        // When
        string label = "label";
        root.AddChild(label, ReadOnlyMemory<float>.Empty);
        TaxonomyNode child;
        // Then
        Assert.True(root.TryGetChild(label, out child));
        Assert.NotNull(child);
        Assert.Same(root, child.Parent);
        Assert.Equal(label, child.Label);
    }

    [Fact]
    public void TryGetChild_WithUncorrectArgument_NotReturnsChild()
    {
        // Given
        TaxonomyNode root = new TaxonomyNode("root", 0, ReadOnlyMemory<float>.Empty);
        // When
        string label = "label";
        root.AddChild(label, ReadOnlyMemory<float>.Empty);
        TaxonomyNode child;
        // Then
        Assert.False(root.TryGetChild("label2", out child));
        Assert.Null(child);
    }
}