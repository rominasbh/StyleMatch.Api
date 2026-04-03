public interface IImageTransformService
{
    Task<TransformResult> GenerateAsync(IFormFile? image, string stylePrompt);
}