namespace MinBok.AI;

public class AiProviderFactory
{
    private readonly IServiceProvider _serviceProvider;
    private readonly Dictionary<string, Type> _providers = new();

    public AiProviderFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _providers["openai"] = typeof(OpenAiProvider);
    }

    public IAiProvider GetProvider(string name)
    {
        if (!_providers.TryGetValue(name, out var type))
            throw new ArgumentException($"Unknown AI provider: {name}");

        return (IAiProvider)_serviceProvider.GetService(type)!;
    }
}