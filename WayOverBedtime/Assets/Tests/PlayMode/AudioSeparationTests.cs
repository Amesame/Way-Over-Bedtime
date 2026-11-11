using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class AudioSeparationTests
{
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
