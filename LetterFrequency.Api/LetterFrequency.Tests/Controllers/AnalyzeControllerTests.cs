using LetterFrequency.Api.Controllers;
using LetterFrequency.Api.IRepository;
using LetterFrequency.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using System.Collections.Generic;

namespace LetterFrequency.Tests.Controllers
{
    public class AnalyzeControllerTests
    {
        [Fact]
        public void Analyze_ShouldReturnOkWithCounts()
        {
            // Arrange
            var mockService = new Mock<ILetterCounterService>();
            mockService
                .Setup(s => s.CountLetters("test"))
                .Returns(new Dictionary<char, int>
                {
                    { 't', 2 },
                    { 'e', 1 },
                    { 's', 1 }
                });

            var controller = new AnalyzeController(mockService.Object);

            var request = new AnalyzeRequest { Text = "test" };

            // Act
            var result = controller.Analyze(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<AnalyzeResponse>(okResult.Value);

            Assert.Equal(2, response.Counts["T"]);
            Assert.Equal(1, response.Counts["E"]);
            Assert.Equal(1, response.Counts["S"]);
        }

        [Fact]
        public void Analyze_ShouldHandleNullText()
        {
            var mockService = new Mock<ILetterCounterService>();
            mockService
                .Setup(s => s.CountLetters(""))
                .Returns(new Dictionary<char, int>());

            var controller = new AnalyzeController(mockService.Object);

            var request = new AnalyzeRequest { Text = null };

            var result = controller.Analyze(request);

            Assert.IsType<OkObjectResult>(result);
        }
    }
}
