using Capstone.ThoughtsLog.Domain.Enums;

namespace Capstone.ThoughtsLog.Domain.Entities;

public class Capture
{
    public Guid Id { get; private set; }

    public string Text { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public CaptureStatus CaptureStatus { get; set; }

    public string? Category { get; private set; }

    public string? SubCategory { get; private set; }

    public TimeSpan? Duration { get; private set; }
    private Capture()
    {
        Text = string.Empty;
    }

    public static Capture CreateCapture(string text, DateTime createdAt)
    {
        ArgumentException.ThrowIfNullOrEmpty(text, nameof(text));

        return new Capture
        {
            Id = Guid.NewGuid(),
            Text = text,
            CreatedAt = createdAt,
            CaptureStatus = CaptureStatus.New
        };
    }

    /// <summary>
    /// Called after the AI agent has processed the audio and has extracted the category,
    /// sub-category and how long the user was distracted for this capture.
    /// </summary>
    /// <param name="category">The category of the capture.</param>
    /// <param name="subCategory">The sub-cateogry of the capture</param>
    /// <param name="duration">How long the user was distracted from this capture, extracted from the audio itself.</param>
    public void Categorize(string category, string subCategory, TimeSpan duration)
    {
        ArgumentException.ThrowIfNullOrEmpty(category, nameof(category));
        ArgumentException.ThrowIfNullOrEmpty(subCategory, nameof(subCategory));
        
        Category = category;
        SubCategory = subCategory;
        Duration = duration;
        CaptureStatus = CaptureStatus.Processed;
    }
}