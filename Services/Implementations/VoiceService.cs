using Bingoly.Services.Interfaces;
using System.Speech.Synthesis;

namespace Bingoly.Services.Implementations
{
    public class VoiceService : IVoiceService, IDisposable
    {
        private readonly SpeechSynthesizer _synthesizer;
        private bool _disposed = false;

        public VoiceService()
        {
            _synthesizer = new SpeechSynthesizer();

            _synthesizer.Rate = 0;
            _synthesizer.Volume = 100;
            _synthesizer.SelectVoice("Microsoft Zira");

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

        public void Dispose()
        {
            if (!_disposed)
            {
                _synthesizer?.SpeakAsyncCancelAll();
                _synthesizer?.Dispose();
                _disposed = true;
            }
        }
    }
}
