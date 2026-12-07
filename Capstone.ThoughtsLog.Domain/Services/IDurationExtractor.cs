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
    /// <param name="message">The transcribed text of the capture.</param>
    TimeSpan ExtractDuration(string message);
}
