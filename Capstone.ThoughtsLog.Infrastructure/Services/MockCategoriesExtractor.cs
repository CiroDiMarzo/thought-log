using Capstone.ThoughtsLog.Domain.Entities;
using Capstone.ThoughtsLog.Domain.Services;

namespace Capstone.ThoughtsLog.Infrastructure.Services;

public class MockCategoriesExtractor : ICategoriesExtractor
{
    private TaxonomyNode _root;
    public MockCategoriesExtractor()
    {
        _root = new TaxonomyNode("root", 0, ReadOnlyMemory<float>.Empty);
        var random = new Random();
        
        var c1 = _root.AddChild("distrazione", new ReadOnlyMemory<float>([random.NextSingle()]));
        c1.AddChild("social", new ReadOnlyMemory<float>([random.NextSingle()]));
        c1.AddChild("video", new ReadOnlyMemory<float>([random.NextSingle()]));
        c1.AddChild("famiglia", new ReadOnlyMemory<float>([random.NextSingle()]));
        c1.AddChild("navigazioneweb", new ReadOnlyMemory<float>([random.NextSingle()]));
        c1.AddChild("giochi", new ReadOnlyMemory<float>([random.NextSingle()]));
        c1.AddChild("notifiche", new ReadOnlyMemory<float>([random.NextSingle()]));
        
        var c2 = _root.AddChild("dimenticanza", new ReadOnlyMemory<float>([random.NextSingle()]));
        c2.AddChild("casa", new ReadOnlyMemory<float>([random.NextSingle()]));
        c2.AddChild("fuoricasa", new ReadOnlyMemory<float>([random.NextSingle()]));
        c2.AddChild("commissioni", new ReadOnlyMemory<float>([random.NextSingle()]));
        
        var c3 = _root.AddChild("preoccupazione", new ReadOnlyMemory<float>([random.NextSingle()]));
        c3.AddChild("famiglia", new ReadOnlyMemory<float>([random.NextSingle()]));
        c3.AddChild("salute", new ReadOnlyMemory<float>([random.NextSingle()]));
        c3.AddChild("soldi", new ReadOnlyMemory<float>([random.NextSingle()]));
        c3.AddChild("lavoro", new ReadOnlyMemory<float>([random.NextSingle()]));
        
        var c4 = _root.AddChild("interruzione", new ReadOnlyMemory<float>([random.NextSingle()]));
        c4.AddChild("telefono", new ReadOnlyMemory<float>([random.NextSingle()]));
        c4.AddChild("personeincasa", new ReadOnlyMemory<float>([random.NextSingle()]));
        c4.AddChild("colleghi", new ReadOnlyMemory<float>([random.NextSingle()]));
        
        var c5 = _root.AddChild("attivitàpratica", new ReadOnlyMemory<float>([random.NextSingle()]));
        c5.AddChild("spesa", new ReadOnlyMemory<float>([random.NextSingle()]));
        c5.AddChild("casaeriparazioni", new ReadOnlyMemory<float>([random.NextSingle()]));
        c5.AddChild("burocrazia", new ReadOnlyMemory<float>([random.NextSingle()]));
        c5.AddChild("cucina", new ReadOnlyMemory<float>([random.NextSingle()]));
        
        var c6 = _root.AddChild("lavoro", new ReadOnlyMemory<float>([random.NextSingle()]));
        c6.AddChild("coding", new ReadOnlyMemory<float>([random.NextSingle()]));
        c6.AddChild("riunioni", new ReadOnlyMemory<float>([random.NextSingle()]));
        c6.AddChild("messaggi", new ReadOnlyMemory<float>([random.NextSingle()]));
    }

    public TaxonomyNode ExtractCategories(Capture capture)
    {
        ArgumentNullException.ThrowIfNull(capture, nameof(capture));

        var random = new Random();

        var root = new TaxonomyNode("root", 0, ReadOnlyMemory<float>.Empty);

        var c1 = _root.Children.ElementAt(random.Next(0, _root.Children.Count));
        var c1_copy = root.AddChild(c1.Label, c1.Embedding);

        var c2 = c1.Children.ElementAt(random.Next(0, c1.Children.Count));
        c1_copy.AddChild(c2.Label, c2.Embedding);

        return root;
    }
}