using LetterFrequency.Api.IRepository;

namespace LetterFrequency.Api.Repository
{
    public class LetterCounterService : ILetterCounterService
    {
        public Dictionary<char, int> CountLetters(string? text)
        {

            var input = (text ?? string.Empty).ToLowerInvariant();

            var result = new Dictionary<char, int>();

            for (char c = 'a'; c <= 'z'; c++)
            {
                result[c] = 0;
            }

            foreach (var ch in input)
            {
                if (ch >= 'a' && ch <= 'z')
                {
                    result[ch]++;
                }
            }

            return result;
        }
    }
}
