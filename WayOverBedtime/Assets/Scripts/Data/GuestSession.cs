using System;
using UnityEngine;

namespace WayOverBedtime.Data
{
    [Serializable]
    public sealed class GuestSessionData
    {
        public string guestId;
        public string nickname;
        public string bearerToken;
        public string deletionId;

        public bool IsRegistered => !string.IsNullOrEmpty(bearerToken);
    }

    /// <summary>
    /// Stores the one-time guest token. Android builds encrypt the JSON with an
    /// AES/GCM key held by the Android Keystore; the editor/desktop fallback is
    /// the app-private PlayerPrefs store. The iOS Keychain remains a reported gap.
    /// </summary>
    public static class GuestSession
    {
        private const string Key = "wayoverbedtime.guest.session.v1";
        private const string EncryptedPrefix = "enc:";
        private const string PlainPrefix = "plain:";
        private const string AndroidStoreClass = "com.smaicao.wayoverbedtime.KeystoreTokenStore";

#if UNITY_EDITOR
        // Keep guest fixtures alongside the isolated campaign in tests and Game View captures.
        private static string FixturePath => string.IsNullOrEmpty(LocalStore.EditorRootOverride)
            ? null : System.IO.Path.Combine(LocalStore.EditorRootOverride, "guest-session.json");
#endif

        public static GuestSessionData Load()
        {
#if UNITY_EDITOR
            if (FixturePath is string path)
                return Parse(System.IO.File.Exists(path) ? System.IO.File.ReadAllText(path) : null);
#endif
            string stored = PlayerPrefs.GetString(Key, string.Empty);
            var session = Parse(stored);
#if UNITY_ANDROID && !UNITY_EDITOR
            if (session.IsRegistered && !stored.StartsWith(EncryptedPrefix, StringComparison.Ordinal) && !TrySave(session, out _))
                return new GuestSessionData();
#endif
            return session;
        }

        private static GuestSessionData Parse(string stored)
        {
            if (string.IsNullOrEmpty(stored))
            {
                return new GuestSessionData();
            }

            string json = Decode(stored);
            if (string.IsNullOrEmpty(json))
            {
                return new GuestSessionData();
            }

            try
            {
                return JsonUtility.FromJson<GuestSessionData>(json) ?? new GuestSessionData();
            }
            catch (Exception)
            {
                return new GuestSessionData();
            }
        }

        public static void Save(GuestSessionData data)
        {
            if (!TrySave(data, out var error)) throw new InvalidOperationException(error);
        }

        public static bool TrySave(GuestSessionData data, out string error)
        {
            error = null;
            try
            {
                string json = JsonUtility.ToJson(data ?? new GuestSessionData());
#if UNITY_EDITOR
                if (FixturePath is string path)
                {
                    System.IO.Directory.CreateDirectory(LocalStore.EditorRootOverride);
                    System.IO.File.WriteAllText(path, Encode(json));
                    return true;
                }
#endif
                PlayerPrefs.SetString(Key, Encode(json));
                PlayerPrefs.Save();
                return true;
            }
            catch (Exception) { error = "Guest identity could not be stored securely. Try again later."; return false; }
        }

        public static void Clear()
        {
#if UNITY_EDITOR
            if (FixturePath is string path)
            {
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                return;
            }
#endif
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }

        private static string Encode(string json)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (AndroidJavaClass store = new AndroidJavaClass(AndroidStoreClass))
                {
                    string encrypted = store.CallStatic<string>("encrypt", json);
                    if (!string.IsNullOrEmpty(encrypted))
                    {
                        return EncryptedPrefix + encrypted;
                    }
                }
            }
            catch (Exception)
            {
                throw new InvalidOperationException("Android Keystore unavailable.");
            }
#endif
#if UNITY_ANDROID && !UNITY_EDITOR
            throw new InvalidOperationException("Android Keystore returned no encrypted data.");
#else
            return PlainPrefix + json;
#endif
        }

        private static string Decode(string stored)
        {
            if (stored.StartsWith(EncryptedPrefix, StringComparison.Ordinal))
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                try
                {
                    using (AndroidJavaClass store = new AndroidJavaClass(AndroidStoreClass))
                    {
                        return store.CallStatic<string>("decrypt", stored.Substring(EncryptedPrefix.Length));
                    }
                }
                catch (Exception)
                {
                    Debug.LogWarning("Could not decrypt the guest session.");
                    return string.Empty;
                }
#else
                return string.Empty;
#endif
            }

            if (stored.StartsWith(PlainPrefix, StringComparison.Ordinal))
            {
                return stored.Substring(PlainPrefix.Length);
            }

            // Legacy plain JSON without a prefix.
            return stored;
        }
    }
}
