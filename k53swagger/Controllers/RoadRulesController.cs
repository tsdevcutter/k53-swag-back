using k53swagger.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace k53swagger.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoadRulesController : ControllerBase
    {
        private readonly string _jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "rules.json");

        private List<RoadRule> GetRulesFromFile()
        {
            var jsonString = System.IO.File.ReadAllText(_jsonPath);
            var root = JsonSerializer.Deserialize<RoadRulesRoot>(jsonString, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            return root?.Questions ?? new List<RoadRule>();
        }

        [HttpGet]
        public ActionResult<IEnumerable<RoadRule>> GetAllRules()
        {
            return Ok(GetRulesFromFile());
        }

        [HttpGet("{id}")]
        public ActionResult<RoadRule> GetRuleById(int id)
        {
            var rule = GetRulesFromFile().FirstOrDefault(r => r.Id == id);
            return rule == null ? NotFound() : Ok(rule);
        }

        [HttpGet("random")]
        public ActionResult<RoadRule> GetRandomRule()
        {
            var rules = GetRulesFromFile();
            if (!rules.Any()) return NotFound();

            var random = new Random();
            return Ok(rules[random.Next(rules.Count)]);
        }
    }
}
