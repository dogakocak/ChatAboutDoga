using ChatAboutDoga.Core.Application;
using System.Text;

namespace ChatAboutDoga.ConsoleApp.Infrastructure;
public class PromptProvider : IPromptProvider
{
    private readonly string _filePath;

    public PromptProvider()
    {
        _filePath = Path.Combine(AppContext.BaseDirectory, "Prompts", "SystemInstruction.md");
    }
    public async Task<string> GetSystemPromptAsync(CancellationToken ct)
    {
        if (!File.Exists(_filePath))
            throw new FileNotFoundException("Prompt file could not found.", _filePath);

        return await File.ReadAllTextAsync(_filePath, Encoding.UTF8, ct);
    }
}
