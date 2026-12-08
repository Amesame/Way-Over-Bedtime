using NUnit.Framework;
using UnityEngine;
using WayOverBedtime.Audio;

public class SoundDatabaseTests
{
    [Test]
    public void AddLookupAndRemoveDynamicSounds()
    {
        SoundDatabase db = ScriptableObject.CreateInstance<SoundDatabase>();
        AudioClip clipA = AudioClip.Create("sfx-a", 1024, 1, 44100, false);
        AudioClip clipB = AudioClip.Create("music-b", 1024, 1, 44100, false);

        try
        {
            SoundEntry sfx = db.AddEntry("CustomDoorSlam", SoundCategory.Sfx, clipA, "Door Slam", 0.85f, 1.1f, true, 0.05f, false);
            SoundEntry music = db.AddEntry("CustomBossTheme", SoundCategory.Music, clipB, "Boss Theme");

            Assert.IsNotNull(sfx);
            Assert.IsNotNull(music);
            Assert.AreEqual(2, db.Sounds.Count);

            Assert.IsTrue(db.TryGetEntry("customdoorslam", out SoundEntry found));
            Assert.AreSame(sfx, found);
            Assert.AreSame(clipA, db.GetClip("CustomDoorSlam"));
            Assert.IsTrue(music.loop);
            Assert.IsFalse(sfx.loop);

            SoundEntry duplicate = db.AddEntry("CustomDoorSlam", SoundCategory.Sfx, clipA);
            Assert.AreEqual("CustomDoorSlam2", duplicate.id);

            Assert.IsTrue(db.RemoveEntry("CustomDoorSlam"));
            Assert.IsFalse(db.Contains("CustomDoorSlam"));
            Assert.AreEqual(2, db.Sounds.Count);
        }
        finally
        {
            Object.DestroyImmediate(clipA);
            Object.DestroyImmediate(clipB);
            Object.DestroyImmediate(db);
        }
    }

    [Test]
    public void DefaultDatabaseHasAllBuiltInSoundsAssigned()
    {
        SoundDatabase db = SoundDatabase.LoadDefault();
        Assert.IsNotNull(db, "Default SoundDatabase asset should exist at Assets/Resources/Audio/SoundDatabase.asset");

        string[] requiredIds =
        {
            SoundIds.Ambience1,
            SoundIds.Ambience2,
            SoundIds.PhoneToggle,
            SoundIds.PhonePowerToggle,
            SoundIds.ParentFootsteps,
            SoundIds.ParentRunningFootsteps,
            SoundIds.ParentCheck,
            SoundIds.ParentBreathe,
            SoundIds.ParentLeave,
            SoundIds.Breathe1,
            SoundIds.Breathe2,
            SoundIds.JumpScare,
            SoundIds.MotherJumpScare,
            SoundIds.FatherJumpScare,
            SoundIds.ShadowJumpScare,
            SoundIds.PandaJumpScare,
            SoundIds.NormalMusic,
            SoundIds.MotherMusic,
            SoundIds.FatherMusic,
            SoundIds.ShadowMusic
        };

        foreach (string id in requiredIds)
        {
            Assert.IsTrue(db.TryGetEntry(id, out SoundEntry entry), $"Missing entry for {id}");
            Assert.IsNotNull(entry.clip, $"Missing AudioClip for {id}");
        }

        Assert.IsTrue(db.TryGetEntry(SoundIds.UiMusic, out _), "Missing entry for UiMusic");
    }
}
