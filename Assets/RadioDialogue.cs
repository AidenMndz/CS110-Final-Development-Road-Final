using UnityEngine;

internal sealed class RadioDialogue
{
    private readonly AudioSource source;
    private readonly AudioClip[] voices = new AudioClip[2];
    private float started;
    private int sounded;
    private int voice;
    public string Speaker { get; private set; }
    public string Line { get; private set; }
    public bool Active => Line != null;
    public float Age => Time.unscaledTime - started;
    public int VisibleCount => Mathf.Min(Line?.Length ?? 0, (int)(Age * 44));

    public RadioDialogue(GameObject host)
    {
        if (Object.FindFirstObjectByType<AudioListener>() == null) host.AddComponent<AudioListener>();
        source = host.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0;
        for (int index = 0; index < voices.Length; index++)
        {
            const int rate = 22050;
            float frequency = index == 0 ? 310 : 520;
            var samples = new float[1120];
            for (int i = 0; i < samples.Length; i++)
            {
                float wave = Mathf.Repeat(i * frequency / rate, 1) < 0.36f ? 1 : -1;
                samples[i] = wave * 0.13f * Mathf.Min(1, i / 55f) * (1f - i / (float)samples.Length);
            }
            voices[index] = AudioClip.Create(index == 0 ? "Atlas radio" : "Ember radio", samples.Length, 1, rate, false);
            voices[index].SetData(samples, 0);
        }
    }

    public void Open(string line, bool ember)
    {
        Speaker = ember ? "EMBER" : "ATLAS";
        voice = ember ? 1 : 0;
        Line = line;
        started = Time.unscaledTime;
        sounded = 0;
    }

    public void Tick()
    {
        if (VisibleCount < sounded + 4) return;
        source.pitch = sounded % 3 == 0 ? 0.9f : 1.1f;
        source.PlayOneShot(voices[voice]);
        sounded = VisibleCount;
    }

    public void Advance()
    {
        if (VisibleCount < Line.Length)
        {
            started = Time.unscaledTime - Line.Length / 44f - 0.01f;
            sounded = Line.Length;
        }
        else Close();
    }

    public void Close() { source.Stop(); Line = null; }
    public void Dispose()
    {
        foreach (AudioClip voiceClip in voices) Object.Destroy(voiceClip);
    }
}
