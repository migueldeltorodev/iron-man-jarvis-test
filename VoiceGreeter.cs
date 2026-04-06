using System.Speech.Synthesis;

namespace IronManMode;

public class VoiceGreeter
{
    public static void SayWelcome(string message = "Bienvenido de nuevo, señor David")
    {
        Task.Run(() =>
        {
            using var synth = new SpeechSynthesizer();
            synth.Rate = -1;
            synth.Volume = 90;
            synth.Speak(message);
        });
    }
}