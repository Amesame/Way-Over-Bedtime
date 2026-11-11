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

        public static GuestSessionData Load()
        {
            string stored = PlayerPrefs.GetString(Key, string.Empty);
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
            string json = JsonUtility.ToJson(data ?? new GuestSessionData());
            PlayerPrefs.SetString(Key, Encode(json));
            PlayerPrefs.Save();
        }

        public static void Clear()
        {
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
                Debug.LogWarning("Android Keystore unavailable; storing the guest session in app-private preferences.");
            }
#endif
            return PlainPrefix + json;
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
