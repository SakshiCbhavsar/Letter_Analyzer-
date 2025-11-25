namespace LetterFrequency.Client.DTO
{
    public class AnalyzeResponseDto
    {
        public Dictionary<string, int> Counts { get; set; } = new();
    }
}
