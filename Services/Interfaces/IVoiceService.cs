namespace Bingoly.Services.Interfaces
{
    public interface IVoiceService
    {
        void SpeakText(string text);
        IReadOnlyList<string> GetAvailableVoices();
    }
}
