using Capstone.ThoughtsLog.Domain.Services;

namespace Capstone.ThoughtsLog.Infrastructure.Services;

public class MockDurationExtractor : IDurationExtractor
{
    public TimeSpan ExtractDuration(string message)
    {
        var random = new Random();

        return TimeSpan.FromSeconds(random.NextInt64(1, 20));
    }
}