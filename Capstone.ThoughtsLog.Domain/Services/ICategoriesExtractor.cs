namespace Capstone.ThoughtsLog.Domain.Services;

public interface ICategoresExtractor
{
    TaxonomyNode ExtractCategories(string message);
}