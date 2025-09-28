namespace Bingoly.Services.Interfaces
{
    public interface IVoiceService
    {
        void SpeakText(string text);
        IReadOnlyList<string> GetAvailableVoices();
        void SetVoice(string voiceName);
        void PlayCorrectSound(string wordtospeak);
        void PlayCorrectSoundOnly();
        void PlayWrongSound();
        void CancelAllSounds();
    }
}
