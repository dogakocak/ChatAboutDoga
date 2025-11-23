using ChatAboutDoga.Core.Application;
using Google.GenAI;
using Google.GenAI.Types;

namespace ChatAboutDoga.ConsoleApp.Infrastructure;

public class GeminiClient : IAiClient
{
    private readonly Client _client;
    private readonly IPromptProvider _promptProvider;

    private Lazy<Task<ConfigBundle>>? _lazyConfig;

    private const string ModelName = "gemini-2.5-flash";

    public GeminiClient(IApiProvider apiProvider, IPromptProvider promptProvider)
    {
        var apiKey = apiProvider?.GetApiKey()
            ?? throw new ArgumentNullException(nameof(apiProvider), "API Key cannot be null.");

        _promptProvider = promptProvider ?? throw new ArgumentNullException(nameof(promptProvider));

        _client = string.IsNullOrWhiteSpace(apiKey)
            ? new Client()
            : new Client(apiKey: apiKey);
    }

    public async Task<string> GetResponseAsync(string prompt, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            throw new ArgumentException("Prompt cannot be empty.", nameof(prompt));

        var content = new Content
        {
            Role = "user",
            Parts = [new Part { Text = prompt }]
        };

        _lazyConfig ??= new Lazy<Task<ConfigBundle>>(() => InitializeConfigAsync(ct));

        var configBundle = await _lazyConfig.Value.ConfigureAwait(false);

        var response = await _client.Models
            .GenerateContentAsync(ModelName, content, configBundle.Config)
            .ConfigureAwait(false);

        return GeminiResponseParser.Parse(response);
    }

    private async Task<ConfigBundle> InitializeConfigAsync(CancellationToken ct)
    {
        var systemPrompt = await _promptProvider
            .GetSystemPromptAsync(CancellationToken.None)
            .ConfigureAwait(false);

        var systemInstruction = new Content
        {
            Role = "system",
            Parts = [new Part { Text = systemPrompt }]
        };

        var config = new GenerateContentConfig
        {
            SystemInstruction = systemInstruction,
            Temperature = 0.3f
        };

        return new ConfigBundle(systemInstruction, config);
    }
}