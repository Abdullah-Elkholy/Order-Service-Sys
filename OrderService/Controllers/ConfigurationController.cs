using Microsoft.AspNetCore.Mvc;

namespace OrderService.Controllers
{
    public class ConfigurationController : ControllerBase
    {
        // declaring the built-in configuration and environment
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        public ConfigurationController(IConfiguration configuration, IWebHostEnvironment env)
        {
            _configuration = configuration;
            _env = env;
        }
        [HttpGet("Welcome")]
        public string GetWelcomeMessage()
        {
            return _configuration["ReadAppSettings:WelcomeMessage"];
        }
        [HttpGet("Email")]
        public string GetEmail()
        {
            return _configuration["ReadAppSettings:Email"];
        }
        [HttpGet("env")]
        public string GetEnvironment() => _env.EnvironmentName;
    }
}
