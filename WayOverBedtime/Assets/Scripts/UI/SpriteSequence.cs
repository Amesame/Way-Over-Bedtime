using System;
using UnityEngine;

/// <summary>Painted keys with their own durations; sampled only from the owner's clock.</summary>
[Serializable]
public sealed class SpriteSequence
{
    public Sprite[] frames = Array.Empty<Sprite>();
    public float[] durations = Array.Empty<float>();
    public float Duration
    {
        get
        {
            float total = 0;
            for (int i = 0; i < frames.Length; i++) total += Seconds(i);
            return total;
        }
    }
    private float Seconds(int index) => index < durations.Length ? Mathf.Max(.001f, durations[index]) : .1f;
    public Sprite Sample(float time, Sprite fallback = null, bool loop = true)
    {
        if (frames == null || frames.Length == 0) return fallback;
        float duration = Duration;
        time = loop ? Mathf.Repeat(Mathf.Max(0, time), duration) : Mathf.Clamp(time, 0, duration);
        for (int i = 0; i < frames.Length; i++)
        {
            float seconds = Seconds(i);
            if (time < seconds || i == frames.Length - 1) return frames[i] != null ? frames[i] : fallback;
            time -= seconds;
        }
        return fallback;
    }
}
