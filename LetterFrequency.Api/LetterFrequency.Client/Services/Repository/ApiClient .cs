
using LetterFrequency.Client.DTO;
using LetterFrequency.Client.Services.IRepository;
using System.Net.Http.Json;

namespace LetterFrequency.Client.Services.Repository
{
    public class ApiClient : IApiClient
    {
        private readonly HttpClient _http;

        public ApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<Dictionary<string, int>> AnalyzeTextAsync(string text)
        {
            var req = new { Text = text };

            var resp = await _http.PostAsJsonAsync("api/analyze/analyze", req);
            resp.EnsureSuccessStatusCode();

            var body = await resp.Content.ReadFromJsonAsync<AnalyzeResponseDto>();
            return body?.Counts ?? new Dictionary<string, int>();
        }



    }
}