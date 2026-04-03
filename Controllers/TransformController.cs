using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class TransformController : ControllerBase
{
    private readonly IImageTransformService _transform;
    private readonly IStyleVectorService _style;

    public TransformController(IImageTransformService transform, IStyleVectorService style)
    {
        _transform = transform;
        _style = style;
    }

    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromForm] TransformRequest request)
    {
        var stylePrompt = await _style.GetStylePromptAsync(request.StylePreset);
        var result = await _transform.GenerateAsync(request.Image, stylePrompt);
        return Ok(result);
    }

    [HttpGet("health")]
    public IActionResult Health() => Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
}