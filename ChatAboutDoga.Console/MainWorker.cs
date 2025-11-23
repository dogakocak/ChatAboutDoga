using ChatAboutDoga.Core.Application;
using Microsoft.Extensions.Hosting;

namespace ChatAboutDoga.ConsoleApp;

public class MainWorker : BackgroundService
{
    private readonly IAiClient _geminiClient;
    public MainWorker(IAiClient geminiClient)
    {
        _geminiClient = geminiClient;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Console.WriteLine("Chat başladı. Çıkmak için CTRL + C");

        while (!stoppingToken.IsCancellationRequested)
        {
            Console.Write("Herhangi bir şey sor: ");
            var input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                continue;

            var responseTask = _geminiClient.GetResponseAsync(input, stoppingToken);

            var spinner = new[] { "|", "/", "-", "\\" };
            var idx = 0;

            while (!responseTask.IsCompleted && !stoppingToken.IsCancellationRequested)
            {
                Console.Write($"\rDüşünüyorum... {spinner[idx]}");
                idx = (idx + 1) % spinner.Length;
                await Task.Delay(100, stoppingToken);
            }

            if (stoppingToken.IsCancellationRequested)
                break;

            var response = await responseTask;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("\nAssistant: ");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(response);

            Console.ResetColor();
        }
    }
}