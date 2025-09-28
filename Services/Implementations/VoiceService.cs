using Bingoly.Services.Interfaces;
using System.Media;
using System.Speech.Synthesis;

namespace Bingoly.Services.Implementations
{
    public class VoiceService : IVoiceService, IDisposable
    {
        private readonly SpeechSynthesizer _synthesizer;
        private readonly SoundPlayer _correctSoundPlayer;
        private readonly SoundPlayer _wrongSoundPlayer;
        private bool _disposed = false;

        public VoiceService()
        {
            _synthesizer = new SpeechSynthesizer();
            _synthesizer.Rate = 0;
            _synthesizer.Volume = 100;
            _correctSoundPlayer = new SoundPlayer("Assets/Correct.WAV");
            _wrongSoundPlayer = new SoundPlayer("Assets/Incorrect.WAV");
        }

        public void SetVoice(string voiceName)
        {
            _synthesizer.SpeakAsyncCancelAll();
            _synthesizer.SelectVoice(voiceName);
        }

        public void SpeakText(string text)
        {
            if (_disposed)
            {
                return;
            }

            try
            {
                _synthesizer.SpeakAsyncCancelAll();
                _synthesizer.SpeakAsync(text);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in SpeakText: {ex.Message}");
            }
        }
        public IReadOnlyList<string> GetAvailableVoices()
        {
            if (_disposed)
            {
                return [];
            }

            try
            {
                return _synthesizer.GetInstalledVoices().Where(voice => voice.Enabled).Select(voice => voice.VoiceInfo.Name).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetAvailableVoices: {ex.Message}");
                return [];
            }
        }

        public async void PlayCorrectSound(string wordtospeak)
        {
            _correctSoundPlayer.Play();
            await Task.Delay(350);
            SpeakText(wordtospeak);
        }

        public void PlayWrongSound()
        {
            _wrongSoundPlayer.Play();
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _synthesizer?.SpeakAsyncCancelAll();
                _synthesizer?.Dispose();
                _correctSoundPlayer.Dispose();
                _wrongSoundPlayer.Dispose();
                _disposed = true;
            }
        }
    }
}
