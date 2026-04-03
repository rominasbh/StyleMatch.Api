public interface IStyleVectorService
{
    Task<string> GetStylePromptAsync(string stylePreset);
}