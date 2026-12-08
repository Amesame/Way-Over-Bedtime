using System.IO;
using UnityEditor;
using UnityEngine;
using WayOverBedtime.Audio;

namespace WayOverBedtime.EditorTools
{
    public static class SoundDatabaseAssetUtility
    {
        private readonly struct DefaultSoundSpec
        {
            public readonly string Id;
            public readonly string DisplayName;
            public readonly SoundCategory Category;
            public readonly string ClipPath;
            public readonly bool RandomizePitch;
            public readonly bool Loop;

            public DefaultSoundSpec(
                string id,
                string displayName,
                SoundCategory category,
                string clipPath,
                bool randomizePitch = false,
                bool loop = false)
            {
                Id = id;
                DisplayName = displayName;
                Category = category;
                ClipPath = clipPath;
                RandomizePitch = randomizePitch;
                Loop = loop;
            }
        }

        private static readonly DefaultSoundSpec[] BuiltInDefaults =
        {
            new DefaultSoundSpec(SoundIds.UiMusic, "UI / Menu Music", SoundCategory.Music, null, false, true),
            new DefaultSoundSpec(SoundIds.NormalMusic, "Normal Music", SoundCategory.Music, "Assets/UI/Audio/Normal.wav", false, true),
            new DefaultSoundSpec(SoundIds.MotherMusic, "Mother Threat Music", SoundCategory.Music, "Assets/UI/Audio/Mother.wav", false, true),
            new DefaultSoundSpec(SoundIds.FatherMusic, "Father Threat Music", SoundCategory.Music, "Assets/UI/Audio/Father.wav", false, true),
            new DefaultSoundSpec(SoundIds.ShadowMusic, "Shadow Threat Music", SoundCategory.Music, "Assets/UI/Audio/Shadow.wav", false, true),

            new DefaultSoundSpec(SoundIds.Ambience1, "Room Ambience 1 (Vent)", SoundCategory.Ambience, "Assets/Audio/Vent_airflow.wav", false, true),
            new DefaultSoundSpec(SoundIds.Ambience2, "Room Ambience 2 (Clock)", SoundCategory.Ambience, "Assets/Audio/Clock.wav", false, true),

            new DefaultSoundSpec(SoundIds.PhonePowerToggle, "Phone Minigame Audio", SoundCategory.Phone, "Assets/Audio/ReClaimed.mp3", false, true),

            new DefaultSoundSpec(SoundIds.PhoneToggle, "Phone Toggle", SoundCategory.Sfx, "Assets/Audio/Flashlight on.wav", true, false),
            new DefaultSoundSpec(SoundIds.ParentFootsteps, "Parent Footsteps", SoundCategory.Sfx, "Assets/Audio/Footsteps_walking.wav", true, false),
            new DefaultSoundSpec(SoundIds.ParentRunningFootsteps, "Parent Running Footsteps", SoundCategory.Sfx, "Assets/Audio/Horror SFX Free/Character/Footsteps_ running.wav", true, false),
            new DefaultSoundSpec(SoundIds.ParentCheck, "Parent Door Check", SoundCategory.Sfx, "Assets/Audio/Door_squeeky_2.wav", true, false),
            new DefaultSoundSpec(SoundIds.ParentBreathe, "Parent Breathe", SoundCategory.Sfx, "Assets/Audio/Ghost_moan_2.wav", true, false),
            new DefaultSoundSpec(SoundIds.ParentLeave, "Parent Leave", SoundCategory.Sfx, "Assets/Audio/Drawer_close_2.wav", true, false),
            new DefaultSoundSpec(SoundIds.Breathe1, "Player Close Eyes Breathe", SoundCategory.Sfx, "Assets/Audio/Breathing_fast.wav", true, false),
            new DefaultSoundSpec(SoundIds.Breathe2, "Player Open Eyes Breathe", SoundCategory.Sfx, "Assets/Audio/Breathing_slow.wav", true, false),
            new DefaultSoundSpec(SoundIds.JumpScare, "Jump Scare (Default)", SoundCategory.Sfx, "Assets/Audio/Ghost_scream_3.wav", false, false),
            new DefaultSoundSpec(SoundIds.MotherJumpScare, "Mother Jump Scare", SoundCategory.Sfx, "Assets/Audio/Ghost_scream_3.wav", false, false),
            new DefaultSoundSpec(SoundIds.FatherJumpScare, "Father Jump Scare", SoundCategory.Sfx, "Assets/Audio/Ghost_scream_3.wav", false, false),
            new DefaultSoundSpec(SoundIds.ShadowJumpScare, "Shadow Jump Scare", SoundCategory.Sfx, "Assets/Audio/Ghost_scream_3.wav", false, false),
            new DefaultSoundSpec(SoundIds.PandaJumpScare, "Panda Jump Scare", SoundCategory.Sfx, "Assets/Audio/Ghost_scream_3.wav", false, false)
        };

        public static SoundDatabase LoadOrFindDefault()
        {
            SoundDatabase db = AssetDatabase.LoadAssetAtPath<SoundDatabase>(SoundDatabase.DefaultAssetPath);
            if (db != null)
            {
                return db;
            }

            string[] guids = AssetDatabase.FindAssets("t:SoundDatabase");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                return AssetDatabase.LoadAssetAtPath<SoundDatabase>(path);
            }

            return null;
        }

        public static SoundDatabase CreateOrLoadDefaultDatabase()
        {
            SoundDatabase existing = AssetDatabase.LoadAssetAtPath<SoundDatabase>(SoundDatabase.DefaultAssetPath);
            if (existing != null)
            {
                SyncBuiltInDefaults(existing);
                return existing;
            }

            EnsureFolder(Path.GetDirectoryName(SoundDatabase.DefaultAssetPath));

            SoundDatabase created = ScriptableObject.CreateInstance<SoundDatabase>();
            AssetDatabase.CreateAsset(created, SoundDatabase.DefaultAssetPath);
            SyncBuiltInDefaults(created);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return created;
        }

        public static int SyncBuiltInDefaults(SoundDatabase database)
        {
            if (database == null)
            {
                return 0;
            }

            Undo.RecordObject(database, "Sync Built-In Sound Defaults");
            int added = 0;

            for (int i = 0; i < BuiltInDefaults.Length; i++)
            {
                DefaultSoundSpec spec = BuiltInDefaults[i];
                if (database.Contains(spec.Id))
                {
                    continue;
                }

                AudioClip clip = !string.IsNullOrEmpty(spec.ClipPath)
                    ? AssetDatabase.LoadAssetAtPath<AudioClip>(spec.ClipPath)
                    : null;
                database.AddEntry(
                    id: spec.Id,
                    category: spec.Category,
                    clip: clip,
                    displayName: spec.DisplayName,
                    volume: 1f,
                    pitch: 1f,
                    randomizePitch: spec.RandomizePitch,
                    pitchVariance: spec.RandomizePitch ? 0.1f : 0f,
                    loop: spec.Loop);
                added++;
            }

            if (added > 0)
            {
                database.RebuildLookup();
                EditorUtility.SetDirty(database);
                AssetDatabase.SaveAssets();
            }

            return added;
        }

        private static void EnsureFolder(string folderPath)
        {
            if (string.IsNullOrEmpty(folderPath))
            {
                return;
            }

            string normalized = folderPath.Replace("\\", "/");
            if (AssetDatabase.IsValidFolder(normalized))
            {
                return;
            }

            string parent = Path.GetDirectoryName(normalized)?.Replace("\\", "/");
            string leaf = Path.GetFileName(normalized);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }

            AssetDatabase.CreateFolder(parent, leaf);
        }
    }
}
