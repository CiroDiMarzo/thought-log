using Capstone.ThoughtsLog.Domain.Enums;

namespace Capstone.ThoughtsLog.Domain.Entities;

public class Capture
{
    public Guid Id { get; private set; }

    public string Text { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public CaptureStatus Status { get; private set; }

    public Classification? Classification { get; private set; }

    public string? StoragePath { get; private set; }

    public TimeSpan? Duration { get; private set; }
    private Capture()
    {
        Text = string.Empty;
    }

    public static Capture CreateCapture(string text)
    {
        ArgumentException.ThrowIfNullOrEmpty(text, nameof(text));

        return new Capture
        {
            Id = Guid.NewGuid(),
            Text = text,
            CreatedAt = DateTime.UtcNow,
            Status = CaptureStatus.New
        };
    }

    /// <summary>
    /// Called after the AI agent has processed the audio and has extracted the category,
    /// subcategory and how long the user was distracted for this capture.
    /// </summary>
    /// <param name="category">The category of the capture.</param>
    /// <param name="subCategory">The subcategory of the capture</param>
    /// <param name="duration">How long the user was distracted from this capture, extracted from the audio itself.</param>
    public void SetProcessed(Classification classification, TimeSpan duration)
    {
        ArgumentNullException.ThrowIfNull(classification, nameof(classification));
        ArgumentException.ThrowIfNullOrEmpty(classification.Category, nameof(classification.Category));
        ArgumentException.ThrowIfNullOrEmpty(classification.SubCategory, nameof(classification.SubCategory));
        
        if (duration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(duration), $"The duration of the capture must be positive");
            
        if (Status != CaptureStatus.Saved && Status != CaptureStatus.Processed)
            throw new InvalidOperationException($"A capture can only be marked as Processed if its status is Saved or Processed. Current status {Status}");

        Classification = classification;
        Duration = duration;
        Status = CaptureStatus.Processed;
    }

    /// <summary>
    /// When the capture is saved to the database but it's still not processed.
    /// </summary>
    /// <param name="storagePath"></param>
    public void SetSaved(string storagePath)
    {
        ArgumentException.ThrowIfNullOrEmpty(storagePath, nameof(storagePath));

        if(Status != CaptureStatus.New)
            throw new InvalidOperationException($"A capture can only be marked as Saved when the status is New");

        Status = CaptureStatus.Saved;
        StoragePath = storagePath;
    }
}