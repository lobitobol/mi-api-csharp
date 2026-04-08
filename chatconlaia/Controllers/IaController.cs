using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
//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   x100
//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  x1000
namespace chatconlaia.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IaController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public IaController()
        {
            _httpClient = new HttpClient();
        }

        [HttpPost]
        public async Task<IActionResult> ConsultarIA([FromBody] IaRequest request)
        {
            try
            {
                var body = new
                {
                    model = "openai/gpt-3.5-turbo",
                    messages = new[]
                    {
                new { role = "user", content = request.Prompt }
            }
                };

                var json = JsonSerializer.Serialize(body);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer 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");
                _httpClient.DefaultRequestHeaders.Add("HTTP-Referer", "https://localhost:7004");
                _httpClient.DefaultRequestHeaders.Add("X-Title", "MiApiIA");

                var response = await _httpClient.PostAsync(
                    "https://openrouter.ai/api/v1/chat/completions",
                    content
                );

                var result = await response.Content.ReadAsStringAsync();

                var jsonDoc = JsonDocument.Parse(result);

                var texto = jsonDoc
                    .RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();

                return Ok(new { respuesta = texto });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }

    public class IaRequest
    {
        public string Prompt { get; set; }
    }
}