using System.Diagnostics;
using NAudio.Wave;

namespace IronManMode;

public class ClapDetector : IDisposable
{
    private readonly WaveInEvent _waveIn;
    private readonly float _threshold;
    private readonly int _windowMs;
    private DateTime? _firstClapTime;

    public event Action? OnDoubleClap;

    public ClapDetector(float threshold = 0.35f, int windowMs = 800)
    {
        _threshold = threshold;
        _windowMs = windowMs;

        _waveIn = new WaveInEvent
        {
            WaveFormat = new WaveFormat(44100, 1),
            BufferMilliseconds = 50
        };
        _waveIn.DataAvailable += OnDataAvailable;
    }

    public void Start() => _waveIn.StartRecording();
    public void Stop()  => _waveIn.StopRecording();

    private void OnDataAvailable(object? sender, WaveInEventArgs e)
    {
        float rms = CalculateRms(e.Buffer, e.BytesRecorded);
        
        if (rms > 0.01f)
            Debug.WriteLine($"RMS: {rms:F4}");
        
        if (rms < _threshold) return;

        var now = DateTime.UtcNow;

        if (_firstClapTime == null)
        {
            _firstClapTime = now;
            return;
        }

        var elapsed = (now - _firstClapTime.Value).TotalMilliseconds;
        _firstClapTime = null;

        if (elapsed is > 150 && elapsed < _windowMs)
            OnDoubleClap?.Invoke();
    }

    private static float CalculateRms(byte[] buffer, int bytesRecorded)
    {
        var samples = bytesRecorded / 2;
        double sum = 0;
        for (var i = 0; i < bytesRecorded - 1; i += 2)
        {
            var sample = BitConverter.ToInt16(buffer, i);
            var normalized = sample / 32768.0;
            sum += normalized * normalized;
        }
        return (float)Math.Sqrt(sum / samples);
    }

    public void Dispose() => _waveIn.Dispose();
}