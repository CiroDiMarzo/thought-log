using Capstone.ThoughtsLog.Domain.Entities;

namespace Capstone.ThoughtsLog.Domain.Services;

/// <summary>
/// Extracts the category/sub-category of a capture as a path in the taxonomy tree.
/// Today implemented by a mock; tomorrow by an AI-based implementation.
/// </summary>
public interface ICategoriesExtractor
{
    /// <summary>
    /// Returns a two-level taxonomy path (category -> sub-category) for the capture.
    /// </summary>
    /// <param name="capture">The capture to classify.</param>
    TaxonomyNode ExtractCategories(Capture capture);
}
