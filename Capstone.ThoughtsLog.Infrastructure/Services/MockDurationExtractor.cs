using Capstone.ThoughtsLog.Domain.Entities;
using Capstone.ThoughtsLog.Domain.Services;

namespace Capstone.ThoughtsLog.Infrastructure.Services;

public class MockDurationExtractor : IDurationExtractor
{
    private static Random random = Random.Shared;
    public TimeSpan ExtractDuration(Capture capture)
    {
        return TimeSpan.FromMinutes(random.NextInt64(1, 20));
    }
}