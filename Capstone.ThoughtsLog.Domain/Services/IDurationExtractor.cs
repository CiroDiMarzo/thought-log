
using Capstone.ThoughtsLog.Domain.Entities;

namespace Capstone.ThoughtsLog.Domain.Services;

public interface IDurationExtractor
{
    TimeSpan ExtractDuration(Capture capture);
}