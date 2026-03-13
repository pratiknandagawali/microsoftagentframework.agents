using System.Text;
using System.Text.Json;

namespace microsoftagentframework.mcp.foundry.Services
{
    public class FoundryLLMService
    {
        private readonly HttpClient _http;

        public FoundryLLMService(HttpClient http)
        {
            _http = http;
        }

        public async Task<string> Ask(string prompt)
        {
            var request = new
            {
                model = "Phi-4-mini-instruct-generic-cpu:5",
                messages = new[]
                {
                    new { role = "user", content = prompt }
                },
                temperature = 0.2
            };

            var content = new StringContent(
                JsonSerializer.Serialize(request),
                Encoding.UTF8,
                "application/json");

            var response = await _http.PostAsync(
                "http://localhost:61332/v1/chat/completions",
                content);

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var doc = JsonDocument.Parse(json);

            return doc
                .RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();
        }
    }
}