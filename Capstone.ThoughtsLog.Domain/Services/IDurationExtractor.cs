namespace Capstone.ThoughtsLog.Domain.Services;

public interface IDurationExtractor
{
    TimeSpan ExtractDuration(string message);
}