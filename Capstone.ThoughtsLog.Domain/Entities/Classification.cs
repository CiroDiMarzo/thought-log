namespace Capstone.ThoughtsLog.Domain.Entities;

/// <summary>
/// The AI-extracted classification of a capture: a category and its sub-category.
/// </summary>
public record Classification(string Category, string SubCategory);
