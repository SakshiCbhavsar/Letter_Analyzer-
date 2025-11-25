using LetterFrequency.Api.Repository;
using Xunit;

namespace LetterFrequency.Tests.Services
{
    public class LetterCounterServiceTests
    {
        [Fact]
        public void CountLetters_ShouldReturnCorrectCounts()
        {
            // Arrange
            var service = new LetterCounterService();
            string text = "Hello";

            // Act
            var result = service.CountLetters(text);

            // Assert
            Assert.Equal(1, result['h']);
            Assert.Equal(1, result['e']);
            Assert.Equal(2, result['l']);
            Assert.Equal(1, result['o']);
        }

        [Fact]
        public void CountLetters_ShouldHandleNullInput()
        {
            var service = new LetterCounterService();

            var result = service.CountLetters(null);

            // All letters should be initialized to 0
            Assert.All(result.Values, v => Assert.Equal(0, v));
        }

        [Fact]
        public void CountLetters_ShouldIgnoreNonAlphabetCharacters()
        {
            var service = new LetterCounterService();
            string text = "A1B2C3!@#";

            var result = service.CountLetters(text);

            Assert.Equal(1, result['a']);
            Assert.Equal(1, result['b']);
            Assert.Equal(1, result['c']);
        }
    }
}
