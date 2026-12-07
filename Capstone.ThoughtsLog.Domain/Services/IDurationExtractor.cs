using Capstone.ThoughtsLog.Domain.Entities;

namespace Capstone.ThoughtsLog.Domain.Services;

/// <summary>
/// Extracts how long the user was distracted, starting from a capture.
/// Today implemented by a mock; tomorrow by an AI-based implementation.
/// </summary>
public interface IDurationExtractor
{
    /// <summary>
    /// Returns the distraction duration contained in the capture message.
    /// </summary>
    /// <param name="capture">The capture to extract the duration from.</param>
    TimeSpan ExtractDuration(Capture capture);
}
