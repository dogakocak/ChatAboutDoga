namespace ChatAboutDoga.Core.Application
{
    public interface IPromptProvider
    {
        Task<string> GetSystemPromptAsync(CancellationToken ct);
    }
}
