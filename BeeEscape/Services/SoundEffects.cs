using System.Media;

namespace BeeEscape.Services;

/// <summary>
/// Basit ses efektleri. Harici ses dosyasına ihtiyaç duymamak için
/// sesler program açılırken bellekte WAV formatında üretilir.
/// Ses aygıtı yoksa veya hata oluşursa sesler sessizce devre dışı kalır.
/// </summary>
public sealed class SoundEffects : IDisposable
{
    private const int SampleRate = 22050;

    private readonly SoundPlayer? _flap;
    private readonly SoundPlayer? _score;
    private readonly SoundPlayer? _hit;

    public SoundEffects()
    {
        try
        {
            _flap = CreatePlayer(Tone(720, 0.05, 0.25).Concat(Tone(980, 0.04, 0.2)));
            _score = CreatePlayer(Tone(1046, 0.07, 0.3).Concat(Tone(1318, 0.10, 0.3)));
            _hit = CreatePlayer(Tone(220, 0.08, 0.4).Concat(Tone(140, 0.22, 0.4)));
        }
        catch (Exception ex) when (ex is InvalidOperationException or IOException)
        {
            IsEnabled = false;
        }
    }

    /// <summary>Seslerin çalınıp çalınmayacağı.</summary>
    public bool IsEnabled { get; set; } = true;

    public void PlayFlap() => Play(_flap);
    public void PlayScore() => Play(_score);
    public void PlayHit() => Play(_hit);

    private void Play(SoundPlayer? player)
    {
        if (!IsEnabled || player is null) return;
        try
        {
            player.Play(); // asenkron çalar, oyun döngüsünü bekletmez
        }
        catch (Exception ex) when (ex is InvalidOperationException or TimeoutException)
        {
            IsEnabled = false;
        }
    }

    /// <summary>Belirtilen frekans ve sürede, sönümlenen bir sinüs sesi üretir.</summary>
    private static IEnumerable<short> Tone(double frequency, double seconds, double volume)
    {
        int count = (int)(SampleRate * seconds);
        for (int i = 0; i < count; i++)
        {
            double envelope = 1.0 - (double)i / count;           // giderek azalan ses
            double sample = Math.Sin(2 * Math.PI * frequency * i / SampleRate);
            yield return (short)(sample * envelope * volume * short.MaxValue);
        }
    }

    private static SoundPlayer CreatePlayer(IEnumerable<short> samples)
    {
        var player = new SoundPlayer(new MemoryStream(CreateWav(samples.ToArray())));
        player.Load();
        return player;
    }

    /// <summary>16 bit, mono PCM WAV dosyası baytlarını oluşturur.</summary>
    private static byte[] CreateWav(short[] samples)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        int dataSize = samples.Length * sizeof(short);

        writer.Write("RIFF"u8.ToArray());
        writer.Write(36 + dataSize);
        writer.Write("WAVE"u8.ToArray());
        writer.Write("fmt "u8.ToArray());
        writer.Write(16);                 // fmt bölümü boyutu
        writer.Write((short)1);           // PCM
        writer.Write((short)1);           // mono
        writer.Write(SampleRate);
        writer.Write(SampleRate * sizeof(short));
        writer.Write((short)sizeof(short));
        writer.Write((short)16);          // bit derinliği
        writer.Write("data"u8.ToArray());
        writer.Write(dataSize);
        foreach (short s in samples) writer.Write(s);

        writer.Flush();
        return stream.ToArray();
    }

    public void Dispose()
    {
        _flap?.Dispose();
        _score?.Dispose();
        _hit?.Dispose();
    }
}
