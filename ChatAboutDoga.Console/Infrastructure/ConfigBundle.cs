using Google.GenAI.Types;

namespace ChatAboutDoga.ConsoleApp.Infrastructure
{
    public record ConfigBundle(Content SystemInstruction, GenerateContentConfig Config);

}
