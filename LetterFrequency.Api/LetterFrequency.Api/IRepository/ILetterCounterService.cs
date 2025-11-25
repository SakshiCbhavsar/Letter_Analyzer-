namespace LetterFrequency.Api.IRepository
{
    public interface ILetterCounterService
    {
        Dictionary<char, int> CountLetters(string? text);
    }
}
