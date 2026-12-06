namespace Capstone.ThoughtsLog.Domain.Enums;

public enum CaptureStatus
{
    /// <summary>
    /// The default initial status, the entity is not stored yet.
    /// </summary>
    New,

    /// <summary>
    /// The entity is stored in the database, but AI still has not categorized it.
    /// </summary>
    Saved,

    /// <summary>
    ///  The entity is stored in the database, the AI has processed, extracted the category, sub-category and duration.
    /// </summary>
    Processed,

    /// <summary>
    /// The entity is marked for deletion in the database. Audios are not supposed to be
    /// stored indefinitely in the database, they should be deleted after processing.
    /// </summary>
    Deleted
}