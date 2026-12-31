using UnityEngine;

public class AudioFeedback : MonoBehaviour
{
    [SerializeField] private ProcedureController procedure;
    [SerializeField] private AudioSource source;

    [Header("Tones")]
    [SerializeField] private float volume = 0.5f;
    [SerializeField] private float successFrequency = 880f;
    [SerializeField] private float warningFrequency = 200f;
    [SerializeField] private float toneDuration = 0.12f;

    private AudioClip successClip;
    private AudioClip warningClip;

    private void Awake()
    {
        if (source == null)
        {
            source = gameObject.AddComponent<AudioSource>();
        }

        source.playOnAwake = false;

        successClip = CreateTone("SuccessTone", successFrequency, toneDuration);
        warningClip = CreateTone("WarningTone", warningFrequency, toneDuration * 1.5f);
    }

    private void OnEnable()
    {
        if (procedure == null)
        {
            return;
        }

        procedure.StepCompleted += PlaySuccess;
        procedure.WarningRaised += OnWarningRaised;
    }

    private void OnDisable()
    {
        if (procedure == null)
        {
            return;
        }

        procedure.StepCompleted -= PlaySuccess;
        procedure.WarningRaised -= OnWarningRaised;
    }

    private void PlaySuccess()
    {
        source.PlayOneShot(successClip, volume);
    }

    private void OnWarningRaised(string message)
    {
        if (string.IsNullOrEmpty(message))
        {
            return;
        }

        source.PlayOneShot(warningClip, volume);
    }

    private static AudioClip CreateTone(string name, float frequency, float duration)
    {
        const int sampleRate = 22050;

        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        float fadeLength = sampleRate * 0.01f;
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float fadeIn = Mathf.Min(1f, i / fadeLength);
            float fadeOut = Mathf.Min(1f, (sampleCount - 1 - i) / fadeLength);
            float wave = Mathf.Sin(2f * Mathf.PI * frequency * i / sampleRate);
            samples[i] = wave * fadeIn * fadeOut * 0.5f;
        }

        AudioClip clip = AudioClip.Create(name, sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
