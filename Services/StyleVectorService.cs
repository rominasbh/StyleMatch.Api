public class StyleVectorService : IStyleVectorService
{
    private readonly IConfiguration _config;

    // Hardcoded California presets for Phase I
    // Phase II: these get replaced with real Pinecone vector lookups
    private static readonly Dictionary<string, string> _presets = new()
    {
        ["malibu-minimalist"] = "minimalist luxury interior, white oak floors, linen textures, ocean light, California coastal, high-end residential",
        ["santa-barbara-spanish"] = "Spanish Colonial Revival interior, terracotta tiles, wrought iron details, warm plaster walls, California luxury",
        ["silicon-valley-tech-chic"] = "modern tech aesthetic interior, concrete floors, glass walls, clean lines, neutral palette, California modernist"
    };

    public StyleVectorService(IConfiguration config)
    {
        _config = config;
    }

    public Task<string> GetStylePromptAsync(string stylePreset)
    {
        var prompt = _presets.TryGetValue(stylePreset, out var p)
            ? p
            : _presets["malibu-minimalist"];

        return Task.FromResult(prompt);
    }
}