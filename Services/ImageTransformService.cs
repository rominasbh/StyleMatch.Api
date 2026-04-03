using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

public class ImageTransformService : IImageTransformService
{
    private readonly HttpClient _http;
    private readonly string _apiKey;

    public ImageTransformService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _apiKey = config["Replicate:ApiKey"] ?? throw new Exception("Replicate API key not configured");
    }

    public async Task<TransformResult> GenerateAsync(IFormFile? image, string stylePrompt)
{
    var body = new
    {
        version = "ac732df83cea7fff18b8472768c88ad041fa750ff7682a21affe81863cbe77e4",
        input = new
        {
            prompt = stylePrompt,
            negative_prompt = "ugly, blurry, low quality, distorted",
            width = 512,
            height = 512,
            num_inference_steps = 20,
            guidance_scale = 7.5
        }
    };

    for (int attempt = 1; attempt <= 3; attempt++)
    {
        Console.WriteLine($"=== ATTEMPT {attempt} ===");

        var request = new HttpRequestMessage(HttpMethod.Post, "https://api.replicate.com/v1/predictions");
        request.Headers.Authorization = new AuthenticationHeaderValue("Token", _apiKey);
        request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        var response = await _http.SendAsync(request);
        var json = await response.Content.ReadAsStringAsync();

        Console.WriteLine("=== REPLICATE RESPONSE ===");
        Console.WriteLine(json[..Math.Min(300, json.Length)]);

        var prediction = JsonSerializer.Deserialize<JsonElement>(json);

        if (!prediction.TryGetProperty("id", out var idProp))
        {
            await Task.Delay(2000);
            continue;
        }

        var predictionId = idProp.GetString()!;
        var result = await PollForResultAsync(predictionId, stylePrompt);

        if (result != null) return result;

        await Task.Delay(3000);
    }

    throw new Exception("All retry attempts failed");
}
    private async Task<TransformResult?> PollForResultAsync(string predictionId, string stylePrompt)
{
    var pollUrl = $"https://api.replicate.com/v1/predictions/{predictionId}";

    for (int i = 0; i < 30; i++)
    {
        await Task.Delay(3000);

        var request = new HttpRequestMessage(HttpMethod.Get, pollUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Token", _apiKey);

        var response = await _http.SendAsync(request);
        var json = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement>(json);
        var status = result.GetProperty("status").GetString();

        Console.WriteLine($"=== POLL {i+1} STATUS: {status} ===");

        if (status == "succeeded")
        {
            var output = result.GetProperty("output");
            var outputUrl = output.ValueKind == JsonValueKind.Array
                ? output[0].GetString() ?? string.Empty
                : output.GetString() ?? string.Empty;

            return new TransformResult
            {
                OutputImageUrl = outputUrl,
                StyleUsed = stylePrompt,
                Prompt = stylePrompt
            };
        }

        if (status == "failed")
        {
            var error = result.TryGetProperty("error", out var e) ? e.ToString() : "unknown";
            Console.WriteLine($"=== FAILED: {error} ===");
            return null;
        }
    }

    return null;
}
}