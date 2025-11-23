using Google.GenAI.Types;

namespace ChatAboutDoga.ConsoleApp.Infrastructure
{
    public sealed class GeminiResponseParser
    {
        public static string Parse(GenerateContentResponse response)
        {
            var candidate = response.Candidates?.FirstOrDefault();
            if (candidate?.Content?.Parts is null)
                return string.Empty;

            return string.Join(System.Environment.NewLine,
                candidate.Content.Parts
                    .Where(p => !string.IsNullOrWhiteSpace(p.Text))
                    .Select(p => p.Text));
        }
    }
}