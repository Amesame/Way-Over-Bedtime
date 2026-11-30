using System;
using System.IO;
using UnityEngine;

namespace WayOverBedtime.Data
{
    public enum MixChannel { Phone, Mother, Father, Shadow }

    [Serializable]
    public sealed class PreferencesData
    {
        public int schemaVersion = LocalStore.SchemaVersion;
        public float musicVolume = 1f;
        public float effectsVolume = 1f;
        public const float DefaultCueLevel = 0.8f;
        public float[] soundMix = DefaultSoundMix();
        public static float[] DefaultSoundMix() => new[] { 0.35f, DefaultCueLevel, DefaultCueLevel, DefaultCueLevel };
        public bool hapticsEnabled = true;
        public bool reducedFlash;
        public bool reducedVibration;
        public bool tutorialSeen;
        public int[] practiceCompletedNightIds = Array.Empty<int>();
        public float textScale = 1f;
        public bool reducedMotion;
    }

    [Serializable]
    public sealed class NightBest
    {
        public int nightId;
        public string rulesVersion;
        public long elapsedMs;
    }

    [Serializable]
    public sealed class RunRecord
    {
        public string runId;
        public int nightId;
        public string rulesVersion;
        public string outcome;
        public string failureCause;
        public long elapsedActiveMs;
        public string endedAtUtc;
    }

    [Serializable]
    public sealed class ProgressData
    {
        public int schemaVersion = LocalStore.SchemaVersion;
        public int[] completedNightIds = Array.Empty<int>();
        public int unlockedNight = 1;
        public NightBest[] bestTimes = Array.Empty<NightBest>();
        public string[] badgeIds = Array.Empty<string>();
        public RunRecord[] recentResults = Array.Empty<RunRecord>();
        public string[] pendingSubmissionRunIds = Array.Empty<string>();
        public RunSubmission lastVictory;
        public PendingSubmission[] pendingSubmissions = Array.Empty<PendingSubmission>();
        public LeaderboardCache leaderboardCache; // Legacy single-board cache.
        public LeaderboardCache[] leaderboardCaches = Array.Empty<LeaderboardCache>();

        public LeaderboardCache GetBoard(int night, string rules)
        {
            var found = Array.Find(leaderboardCaches ?? Array.Empty<LeaderboardCache>(), b => b != null && b.nightId == night && b.rulesVersion == rules);
            return found ?? (leaderboardCache != null && leaderboardCache.nightId == night && leaderboardCache.rulesVersion == rules ? leaderboardCache : null);
        }

        public void PutBoard(LeaderboardCache board)
        {
            var boards = new System.Collections.Generic.List<LeaderboardCache>(leaderboardCaches ?? Array.Empty<LeaderboardCache>());
            if (leaderboardCache != null && !boards.Exists(b => b.nightId == leaderboardCache.nightId && b.rulesVersion == leaderboardCache.rulesVersion)) boards.Add(leaderboardCache);
            boards.RemoveAll(b => b.nightId == board.nightId && b.rulesVersion == board.rulesVersion);
            boards.Add(board); leaderboardCaches = boards.ToArray(); leaderboardCache = board;
        }
    }

    public enum LoadStatus
    {
        Loaded,
        RecoveredBackup,
        Defaults,
        FutureSchema
    }

    public enum SaveStatus
    {
        Saved,
        FutureSchemaPreserved,
        Failed
    }

    /// <summary>
    /// C6: versioned JSON files with a temporary file and last-valid backup.
    /// A primary that cannot be read falls back to the backup, then defaults.
    /// A future schema is never overwritten.
    /// </summary>
    public sealed class LocalStore
    {
        public const int SchemaVersion = 1;
#if UNITY_EDITOR
        // Editor tests and capture tooling use isolated storage without touching player files.
        public static string EditorRootOverride;
#endif

        private readonly string root;

        public string LastError { get; private set; }

        public LocalStore(string rootDirectory = null)
        {
#if UNITY_EDITOR
            if (string.IsNullOrEmpty(rootDirectory) && !string.IsNullOrEmpty(EditorRootOverride)) rootDirectory = EditorRootOverride;
#endif
            root = string.IsNullOrEmpty(rootDirectory) ? Application.persistentDataPath : rootDirectory;
            Directory.CreateDirectory(root);
        }

        public string PreferencesPath => Path.Combine(root, "preferences.json");
        public string ProgressPath => Path.Combine(root, "progress.json");

        public LoadStatus LoadPreferences(out PreferencesData data)
        {
            LoadStatus status = Load(PreferencesPath, out data);
            var levels = data.soundMix;
            var defaults = PreferencesData.DefaultSoundMix();
            for (int i = 0; i < defaults.Length; i++)
                if (levels != null && i < levels.Length && !float.IsNaN(levels[i]) && !float.IsInfinity(levels[i]))
                    defaults[i] = Mathf.Clamp01(levels[i]);
            data.soundMix = defaults;
            data.textScale = Mathf.Clamp(data.textScale <= 0 || float.IsNaN(data.textScale) ? 1 : data.textScale, 1, 2);
            return status;
        }

        public LoadStatus LoadProgress(out ProgressData data)
        {
            LoadStatus status = Load(ProgressPath, out data);
            // Unity JSON can materialize a null nested object as an empty object.
            if (data.lastVictory != null && string.IsNullOrEmpty(data.lastVictory.runId)) data.lastVictory = null;
            return status;
        }

        public SaveStatus SavePreferences(PreferencesData data)
        {
            return Save(PreferencesPath, data);
        }

        public SaveStatus SaveProgress(ProgressData data)
        {
            return Save(ProgressPath, data);
        }

        private LoadStatus Load<T>(string primaryPath, out T data) where T : class, new()
        {
            LastError = null;
            string backupPath = BackupPath(primaryPath);

            if (TryRead(primaryPath, out data, out bool future))
            {
                return future ? LoadStatus.FutureSchema : LoadStatus.Loaded;
            }

            if (TryRead(backupPath, out data, out future))
            {
                return future ? LoadStatus.FutureSchema : LoadStatus.RecoveredBackup;
            }

            data = new T();
            return LoadStatus.Defaults;
        }

        private SaveStatus Save<T>(string primaryPath, T data) where T : class, new()
        {
            LastError = null;
            string backupPath = BackupPath(primaryPath);
            string tempPath = TempPath(primaryPath);

            bool primaryIsFuture = TryRead(primaryPath, out T _, out bool future) && future;
            bool backupIsFuture = TryRead(backupPath, out T _, out bool backupFuture) && backupFuture;
            if (primaryIsFuture || backupIsFuture) return SaveStatus.FutureSchemaPreserved;

            try
            {
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(tempPath, json);

                if (!TryValidate(tempPath))
                {
                    throw new InvalidDataException("Temporary save file did not validate.");
                }

                if (File.Exists(primaryPath))
                {
                    File.Replace(tempPath, primaryPath, backupPath);
                }
                else
                {
                    File.Move(tempPath, primaryPath);
                }

                return SaveStatus.Saved;
            }
            catch (Exception exception)
            {
                LastError = exception.Message;
                TryDelete(tempPath);
                return SaveStatus.Failed;
            }
        }

        private bool TryRead<T>(string path, out T data, out bool future) where T : class, new()
        {
            data = null;
            future = false;
            if (!File.Exists(path))
            {
                return false;
            }

            try
            {
                string json = File.ReadAllText(path);
                T parsed = JsonUtility.FromJson<T>(json);
                if (parsed == null)
                {
                    return false;
                }

                int version = GetSchemaVersion(parsed);
                if (version > SchemaVersion)
                {
                    future = true;
                    data = new T();
                    return true;
                }

                if (version < 1)
                {
                    return false;
                }

                data = parsed;
                return true;
            }
            catch (Exception exception)
            {
                LastError = exception.Message;
                return false;
            }
        }

        private static int GetSchemaVersion(object value)
        {
            switch (value)
            {
                case PreferencesData preferences:
                    return preferences.schemaVersion;
                case ProgressData progress:
                    return progress.schemaVersion;
                default:
                    return 0;
            }
        }

        private static bool TryValidate(string path)
        {
            try
            {
                string json = File.ReadAllText(path);
                return !string.IsNullOrWhiteSpace(json)
                    && (JsonUtility.FromJson<PreferencesData>(json) != null
                        || JsonUtility.FromJson<ProgressData>(json) != null);
            }
            catch
            {
                return false;
            }
        }

        private static string BackupPath(string path) => path + ".bak";
        private static string TempPath(string path) => path + ".tmp";
        private static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch
            {
                // Best effort cleanup; the original error is already recorded.
            }
        }
    }
}
