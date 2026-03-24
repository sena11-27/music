using UnityEngine;

public class AudioSpectrumManager : MonoBehaviour
{
    private AudioSource musicSource;
    public int resolution = 512;

    [HideInInspector] public float[] spectrum;
    private float[] previousSpectrum;

    public float overallLoudness { get; private set; }
    public float beatValue { get; private set; }
    public float fluteLevel { get; private set; }
    public float hornLevel { get; private set; }
    public float trumpetLevel { get; private set; }
    public float stringsLevel { get; private set; }
    
    void Start()
    {
        if (GameManager.Instance != null)
        {
            musicSource = GameManager.Instance.GetMusicSource();
        }
    }
    void Awake()
    {
        spectrum = new float[resolution];
        previousSpectrum = new float[resolution];
    }

    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsReady) return;
        if (musicSource == null) return;
        musicSource.GetSpectrumData(spectrum, 0, FFTWindow.Blackman);

        CalculateOverallLoudness();
        CalculateBeat();
        CalculateInstrumentLevels();

        spectrum.CopyTo(previousSpectrum, 0);
    }

    void CalculateOverallLoudness()
    {
        float total = 0;
        for (int i = 0; i < resolution; i++) total += spectrum[i];
        overallLoudness = total / resolution;    
    }

    void CalculateBeat()
    {
        float diff = 0;
        for (int i = 0; i < resolution; i++)
        {
            float d = spectrum[i] - previousSpectrum[i];
            if (d > 0) diff += d;
        }
        beatValue = diff;
    }

    void CalculateInstrumentLevels()
    {
        fluteLevel = GetAverageInRange(150, 250);
        hornLevel = GetAverageInRange(40, 80);
        trumpetLevel = GetAverageInRange(60, 100);
        stringsLevel = GetAverageInRange(20, 120);
    }

    float GetAverageInRange(int start, int end)
    {
        float total = 0;
        for (int i = start; i <= end; i++) total += spectrum[i];
        return total / (end - start + 1);
    }
}