namespace LetterFrequency.Api.Models
{
    public class AnalyzeResponse
    {
        public Dictionary<string, int> Counts { get; set; } = new();
    }
}
