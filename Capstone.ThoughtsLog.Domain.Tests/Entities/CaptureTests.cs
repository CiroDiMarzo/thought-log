using Capstone.ThoughtsLog.Domain.Entities;
using Capstone.ThoughtsLog.Domain.Enums;

namespace Capstone.ThoughtsLog.Domain.Tests.Entities;

public class CaptureTests
{
    private static string _category = "category1";
    private static string _subCategory = "subCategory1";
    private static int _duration = 20;
    private static string _text = $"I was distracted with social media for {_duration} minutes";

    private static string _storage = "storage1";

    [Fact]
    public void CreateCapture_WithEmptyText_Throws()
    {
        Assert.Throws<ArgumentException>(() => Capture.CreateCapture(string.Empty));
    }

    [Fact]
    public void SetProcessed_WithWrongStatus_Throws()
    {
        var capture = Capture.CreateCapture(_text);
        Assert.Throws<InvalidOperationException>(() => capture.SetProcessed(new Classification(_category, _subCategory), TimeSpan.FromMinutes(_duration)));
    }

    [Fact]
    public void SetProcessed_WithDefaultDuration_Throws()
    {
        var capture = Capture.CreateCapture(_text);
        Assert.Throws<ArgumentOutOfRangeException>(() => capture.SetProcessed(new Classification(_category, _subCategory), default));
    }

    [Fact]
    public void SetProcessed_WithCorrectArguments_SetsStatusProcessed()
    {
        // Given
        var capture = Capture.CreateCapture(_text);
        capture.SetSaved(_storage);
        // When
        capture.SetProcessed(new Classification(_category, _subCategory), TimeSpan.FromMinutes(_duration));
        // Then
        Assert.Equal(CaptureStatus.Processed, capture.Status);
    }

    [Fact]
    public void SetSaved_WithEmptyArgument_Throws()
    {
        var capture = Capture.CreateCapture(_text);
        Assert.Throws<ArgumentException>(() => capture.SetSaved(string.Empty));
    }

    [Fact]
    public void SetSaved_WithCorrectArgument_SetsStatusSaved()
    {
        // Given
        var capture = Capture.CreateCapture(_text);
        // When    
        capture.SetSaved(_storage);
        // Then
        Assert.Equal(CaptureStatus.Saved, capture.Status);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void SetSaved_WithUnCorrectArgument_SetsStatusSaved(long minutes)
    {
        // Given
        var capture = Capture.CreateCapture(_text);
        capture.SetProcessed(new Classification(_category, _subCategory), TimeSpan.FromMinutes(minutes));
        // When    
        // Then
        Assert.Throws<ArgumentOutOfRangeException>(() => capture.SetSaved(_storage));
    }
}
