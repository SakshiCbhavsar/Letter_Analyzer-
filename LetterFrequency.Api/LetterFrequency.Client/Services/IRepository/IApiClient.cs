
namespace LetterFrequency.Client.Services.IRepository
{
    public interface IApiClient
    {
        Task<Dictionary<string, int>> AnalyzeTextAsync(string text);
    }
}
