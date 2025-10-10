namespace Bingoly.Services.Interfaces
{
    public interface IVoiceService
    {
        void SpeakText(string text);
        IReadOnlyList<string> GetAvailableVoices();
        void SetVoice(string voiceName);
        void SetVolume(int volume);
        void SetRate(int rate);
        void PlayCorrectSound(string wordtospeak);
        void PlayCorrectSoundOnly();
        void PlayWrongSound();
        void CancelAllSounds();
    }
}
