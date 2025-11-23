using ChatAboutDoga.Core.Application;
using Microsoft.Extensions.Configuration;

namespace ChatAboutDoga.ConsoleApp.Infrastructure
{
    public class ApiProvider : IApiProvider
    {
        private readonly IConfiguration _configuration;

        public ApiProvider(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public string? GetApiKey()
        {
            return _configuration["OpenAi:ApiKey"];
        }
    }
}
