using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WayOverBedtime.Core;
using WayOverBedtime.Data;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class AudioSeparationTests
{
    [UnityTest]
    public IEnumerator RaisingPhonePlaysQuieterMusicAndPreservesThreatMix()
    {
        SceneManager.LoadScene("GameScene");
        yield return null;
        yield return null;
        var guide = Object.FindFirstObjectByType<NightBriefingPresenter>();
        guide.CloseHelp();
        guide.briefing.primary.onClick.Invoke();
        while (NightController.Instance.Phase == NightPhase.Preparation) yield return null;

        var audio = AudioManagerScript.Instance;
        audio.SetEffectsVolume(1f);
        audio.SetMusicVolume(0.6f);
        var touch = InputSystem.AddDevice<Touchscreen>();
        try
        {
            Vector2 start = new Vector2(Screen.width * 0.65f, Screen.height * 0.25f);
            Vector2 end = new Vector2(start.x, Screen.height * 0.75f);
            InputSystem.QueueStateEvent(touch, new TouchState { touchId = 1, position = start, phase = TouchPhase.Began });
            yield return null;
            InputSystem.QueueStateEvent(touch, new TouchState { touchId = 1, position = end, phase = TouchPhase.Moved });
            yield return null;
            InputSystem.QueueStateEvent(touch, new TouchState { touchId = 1, position = end, phase = TouchPhase.Ended });
            yield return null;
            Assert.IsTrue(PlayerScript.Instance.IsHoldingPhone());
            Assert.IsFalse(PlayerScript.Instance.IsPhoneOn());
            float deadline = Time.realtimeSinceStartup + 3f;
            while (!PlayerScript.Instance.IsPhoneOn() && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.IsTrue(PlayerScript.Instance.IsPhoneOn());
            Assert.AreSame(audio.phonePowerToggleClip, audio.PhoneSource.clip);
            Assert.AreEqual(0.35f, audio.PhoneSource.volume, 0.001f);

            var cues = new[] { ThreatKind.Mother, ThreatKind.Father, ThreatKind.Shadow };
            var expectedPeakDb = new[] { -7.34f, -2.81f, -4.32f };
            audio.SetEffectsVolume(0.5f);
            Assert.AreEqual(0.175f, audio.PhoneSource.volume, 0.001f);
            for (int i = 0; i < cues.Length; i++)
            {
                var cue = audio.MusicFor(cues[i]);
                Assert.IsNotNull(cue);
                Assert.AreSame(cue, guide.motifs[i + 1]);
                audio.PlayEnemyMusic(cue);
                Assert.AreEqual(0.6f * PreferencesData.DefaultCueLevel, audio.EnemySource.volume, 0.001f);
                var samples = new float[cue.samples * cue.channels];
                Assert.IsTrue(cue.GetData(samples, 0), cue.name);
                float peak = 0f;
                foreach (float sample in samples) peak = Mathf.Max(peak, Mathf.Abs(sample));
                Assert.AreEqual(expectedPeakDb[i], 20f * Mathf.Log10(peak * PreferencesData.DefaultCueLevel), 1f, cue.name);
            }
            PlayerScript.Instance.PutPhoneAway();
            Assert.IsFalse(audio.PhoneSource.isPlaying);
            Assert.AreSame(audio.shadowMusic, audio.EnemySource.clip);
            audio.SetEffectsVolume(0f);
            PlayerScript.Instance.PullPhoneOut();
            float reopenDeadline = Time.realtimeSinceStartup + 3f;
            while (!PlayerScript.Instance.IsPhoneOn() && Time.realtimeSinceStartup < reopenDeadline) yield return null;
            Assert.AreEqual(0f, audio.PhoneSource.volume);
            Assert.AreEqual(0.6f * PreferencesData.DefaultCueLevel, audio.EnemySource.volume, 0.001f);
            audio.SetMusicVolume(0f);
            Assert.AreEqual(0f, audio.EnemySource.volume);
        }
        finally
        {
            InputSystem.RemoveDevice(touch);
        }
    }

    [UnityTest]
    public IEnumerator EnemyAndPhoneAudioUseSeparateSources()
    {
        SceneManager.LoadScene("GameScene");
        yield return null;
        yield return null;

        AudioManagerScript audio = Object.FindFirstObjectByType<AudioManagerScript>();
        Assert.IsNotNull(audio);
        Assert.IsNotNull(audio.EnemySource);
        Assert.IsNotNull(audio.PhoneSource);
        Assert.AreNotSame(audio.EnemySource, audio.PhoneSource);

        AudioClip enemyClip = AudioClip.Create("enemy-test", 4410, 1, 44100, false);
        AudioClip phoneClip = AudioClip.Create("phone-test", 4410, 1, 44100, false);

        audio.PlayEnemyMusic(enemyClip);
        audio.PlayPhoneAudio(phoneClip);

        PlayerScript.Instance.PutPhoneAway();

        Assert.AreSame(enemyClip, audio.EnemySource.clip, "Hiding the phone must not replace enemy audio");
        Assert.AreSame(phoneClip, audio.PhoneSource.clip, "Phone audio must use its own source");

        Object.Destroy(enemyClip);
        Object.Destroy(phoneClip);
    }
}
