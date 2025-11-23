namespace ChatAboutDoga.Core.Application
{
    public interface IAiClient
    {
        Task<string> GetResponseAsync(string prompt, CancellationToken ct = default);
    }
}
