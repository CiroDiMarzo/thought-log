using Capstone.ThoughtsLog.Domain.Entities;

namespace Capstone.ThoughtsLog.Domain.Services;

public interface ICategoriesExtractor
{
    TaxonomyNode ExtractCategories(Capture capture);
}