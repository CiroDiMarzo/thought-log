using Capstone.ThoughtsLog.Domain.Enums;

namespace Capstone.ThoughtsLog.Domain.Entities;

/// <summary>
/// Represents a single captured thought or distraction recorded by the user.
/// Tracks the lifecycle from creation through saving to AI processing.
/// </summary>
public class Capture
{
    /// <summary>
    /// Unique identifier for the capture.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// The raw text content of the capture.
    /// </summary>
    public string Text { get; private set; }

    /// <summary>
    /// UTC timestamp when the capture was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Current lifecycle status of the capture (New, Saved, or Processed).
    /// </summary>
    public CaptureStatus Status { get; private set; }

    /// <summary>
    /// AI-extracted classification (category and subcategory). Null until the capture has been processed.
    /// </summary>
    public Classification? Classification { get; private set; }

    /// <summary>
    /// Filesystem path where the capture's data is stored. Null until the capture has been saved.
    /// </summary>
    public string? StoragePath { get; private set; }

    /// <summary>
    /// Duration of the distraction as extracted from the audio by the AI agent. Null until processed.
    /// </summary>
    public TimeSpan? Duration { get; private set; }

    /// <summary>
    /// Private parameterless constructor for ORM materialization. Initializes <see cref="Text"/> to an empty string.
    /// </summary>
    private Capture()
    {
        Text = string.Empty;
    }

    /// <summary>
    /// Creates a new <see cref="Capture"/> with the given text, a generated ID, the current UTC timestamp,
    /// and an initial status of <see cref="CaptureStatus.New"/>.
    /// </summary>
    /// <param name="text">The text content of the capture. Must not be null or empty.</param>
    /// <returns>A new <see cref="Capture"/> instance in the <see cref="CaptureStatus.New"/> state.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="text"/> is null or empty.</exception>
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
    /// <param name="classification">The AI-extracted classification containing the category and subcategory.</param>
    /// <param name="duration">How long the user was distracted, extracted from the audio itself. Must be positive.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="classification"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="classification"/>'s Category or SubCategory is null or empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="duration"/> is zero or negative.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the capture is not in the Saved or Processed state.</exception>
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
    /// Marks the capture as saved to persistent storage. The capture transitions from
    /// <see cref="CaptureStatus.New"/> to <see cref="CaptureStatus.Saved"/> and is not yet AI-processed.
    /// </summary>
    /// <param name="storagePath">The filesystem path where the capture data has been stored. Must not be null or empty.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="storagePath"/> is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the capture is not in the <see cref="CaptureStatus.New"/> state.</exception>
    public void SetSaved(string storagePath)
    {
        ArgumentException.ThrowIfNullOrEmpty(storagePath, nameof(storagePath));

        if(Status != CaptureStatus.New)
            throw new InvalidOperationException($"A capture can only be marked as Saved when the status is New");

        Status = CaptureStatus.Saved;
        StoragePath = storagePath;
    }
}