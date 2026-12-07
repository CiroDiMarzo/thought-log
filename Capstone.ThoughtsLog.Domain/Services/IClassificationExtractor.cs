using Capstone.ThoughtsLog.Domain.Entities;

namespace Capstone.ThoughtsLog.Domain.Services;

/// <summary>
/// Extracts the category/sub-category of a capture.
/// Today implemented by a mock; tomorrow by an AI-based implementation.
/// </summary>
public interface IClassificationExtractor
{
    /// <summary>
    /// Returns the classification (category and sub-category) for the capture.
    /// </summary>
    /// <param name="capture">The capture to classify.</param>
    Classification ExtractClassification(Capture capture);
}
