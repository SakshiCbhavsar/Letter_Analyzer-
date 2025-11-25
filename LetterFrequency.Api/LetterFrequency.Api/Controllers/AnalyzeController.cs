using LetterFrequency.Api.IRepository;
using LetterFrequency.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LetterFrequency.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalyzeController : ControllerBase
    {
        private readonly ILetterCounterService _letterCounter;

        public AnalyzeController(ILetterCounterService letterCounter)
        {
            _letterCounter = letterCounter;
        }


        [HttpPost("analyze")]
        public IActionResult Analyze([FromBody] AnalyzeRequest request)
        {
            var result = _letterCounter.CountLetters(request.Text ?? "");
            var response = new AnalyzeResponse
            {
                Counts = result.ToDictionary(x => x.Key.ToString().ToUpper(), x => x.Value)
            };
            return Ok(response);
        }
    }
}
