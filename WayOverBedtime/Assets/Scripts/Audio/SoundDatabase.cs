using System;
using System.Collections.Generic;
using UnityEngine;

namespace WayOverBedtime.Audio
{
    public enum SoundCategory
    {
        Sfx = 0,
        Music = 1,
        Ambience = 2,
        Phone = 3
    }

    public static class SoundIds
    {
        public const string Ambience1 = "Ambience1";
        public const string Ambience2 = "Ambience2";
        public const string PhoneToggle = "PhoneToggle";
        public const string PhonePowerToggle = "PhonePowerToggle";
        public const string ParentFootsteps = "ParentFootsteps";
        public const string ParentRunningFootsteps = "ParentRunningFootsteps";
        public const string ParentCheck = "ParentCheck";
        public const string ParentBreathe = "ParentBreathe";
        public const string ParentLeave = "ParentLeave";
        public const string Breathe1 = "Breathe1";
        public const string Breathe2 = "Breathe2";
        public const string JumpScare = "JumpScare";
        public const string MotherJumpScare = "MotherJumpScare";
        public const string FatherJumpScare = "FatherJumpScare";
        public const string ShadowJumpScare = "ShadowJumpScare";
        public const string PandaJumpScare = "PandaJumpScare";
        public const string UiMusic = "UiMusic";
        public const string NormalMusic = "NormalMusic";
        public const string MotherMusic = "MotherMusic";
        public const string FatherMusic = "FatherMusic";
        public const string ShadowMusic = "ShadowMusic";
    }

    [Serializable]
    public sealed class SoundEntry
    {
        public string id = string.Empty;
        public string displayName = string.Empty;
        public SoundCategory category = SoundCategory.Sfx;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
        [Range(0.5f, 2f)] public float pitch = 1f;
        public bool randomizePitch;
        [Range(0f, 0.5f)] public float pitchVariance = 0.1f;
        public bool loop;

        public string EffectiveDisplayName => string.IsNullOrWhiteSpace(displayName) ? id : displayName;

        public float ResolvePitch()
        {
            float basePitch = Mathf.Clamp(pitch, 0.5f, 2f);
            if (!randomizePitch || pitchVariance <= 0f)
            {
                return basePitch;
            }

            return Mathf.Clamp(basePitch + UnityEngine.Random.Range(-pitchVariance, pitchVariance), 0.1f, 3f);
        }
    }

    [CreateAssetMenu(menuName = "Way Over Bedtime/Sound Database", fileName = "SoundDatabase")]
    public sealed class SoundDatabase : ScriptableObject
    {
        public const string DefaultResourcesPath = "Audio/SoundDatabase";
        public const string DefaultAssetPath = "Assets/Resources/Audio/SoundDatabase.asset";

        [SerializeField] private List<SoundEntry> sounds = new List<SoundEntry>();

        private Dictionary<string, SoundEntry> lookup;

        public IReadOnlyList<SoundEntry> Sounds => sounds;

        public static SoundDatabase LoadDefault()
        {
            return Resources.Load<SoundDatabase>(DefaultResourcesPath);
        }

        private void OnEnable()
        {
            RebuildLookup();
        }

        private void OnValidate()
        {
            RebuildLookup();
        }

        public void RebuildLookup()
        {
            if (lookup == null)
            {
                lookup = new Dictionary<string, SoundEntry>(StringComparer.OrdinalIgnoreCase);
            }
            else
            {
                lookup.Clear();
            }

            if (sounds == null)
            {
                sounds = new List<SoundEntry>();
                return;
            }

            for (int i = 0; i < sounds.Count; i++)
            {
                SoundEntry entry = sounds[i];
                if (entry == null || string.IsNullOrWhiteSpace(entry.id))
                {
                    continue;
                }

                string key = entry.id.Trim();
                if (!lookup.ContainsKey(key))
                {
                    lookup.Add(key, entry);
                }
            }
        }

        public bool TryGetEntry(string id, out SoundEntry entry)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                entry = null;
                return false;
            }

            if (lookup == null)
            {
                RebuildLookup();
            }

            return lookup.TryGetValue(id.Trim(), out entry);
        }

        public SoundEntry GetEntry(string id)
        {
            return TryGetEntry(id, out SoundEntry entry) ? entry : null;
        }

        public AudioClip GetClip(string id)
        {
            return TryGetEntry(id, out SoundEntry entry) ? entry.clip : null;
        }

        public bool Contains(string id)
        {
            return TryGetEntry(id, out _);
        }

        public bool HasDuplicateId(string id, SoundEntry exclude = null)
        {
            if (string.IsNullOrWhiteSpace(id) || sounds == null)
            {
                return false;
            }

            string trimmed = id.Trim();
            for (int i = 0; i < sounds.Count; i++)
            {
                SoundEntry candidate = sounds[i];
                if (candidate == null || candidate == exclude || string.IsNullOrWhiteSpace(candidate.id))
                {
                    continue;
                }

                if (string.Equals(candidate.id.Trim(), trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public string GenerateUniqueId(string baseId)
        {
            string cleanBase = string.IsNullOrWhiteSpace(baseId) ? "NewSound" : baseId.Trim();
            if (!Contains(cleanBase))
            {
                return cleanBase;
            }

            int suffix = 2;
            while (Contains(cleanBase + suffix))
            {
                suffix++;
            }

            return cleanBase + suffix;
        }

        public SoundEntry AddEntry(
            string id,
            SoundCategory category,
            AudioClip clip = null,
            string displayName = null,
            float volume = 1f,
            float pitch = 1f,
            bool randomizePitch = false,
            float pitchVariance = 0.1f,
            bool? loop = null)
        {
            if (sounds == null)
            {
                sounds = new List<SoundEntry>();
            }

            string uniqueId = GenerateUniqueId(id);
            bool defaultLoop = loop ?? (category == SoundCategory.Music || category == SoundCategory.Ambience || category == SoundCategory.Phone);

            SoundEntry entry = new SoundEntry
            {
                id = uniqueId,
                displayName = string.IsNullOrWhiteSpace(displayName) ? uniqueId : displayName.Trim(),
                category = category,
                clip = clip,
                volume = Mathf.Clamp01(volume),
                pitch = Mathf.Clamp(pitch, 0.5f, 2f),
                randomizePitch = randomizePitch,
                pitchVariance = Mathf.Clamp(pitchVariance, 0f, 0.5f),
                loop = defaultLoop
            };

            sounds.Add(entry);
            RebuildLookup();
            return entry;
        }

        public bool RemoveEntry(SoundEntry entry)
        {
            if (entry == null || sounds == null)
            {
                return false;
            }

            bool removed = sounds.Remove(entry);
            if (removed)
            {
                RebuildLookup();
            }

            return removed;
        }

        public bool RemoveEntry(string id)
        {
            return TryGetEntry(id, out SoundEntry entry) && RemoveEntry(entry);
        }

        public List<SoundEntry> GetMutableList()
        {
            if (sounds == null)
            {
                sounds = new List<SoundEntry>();
            }

            return sounds;
        }
    }
}
