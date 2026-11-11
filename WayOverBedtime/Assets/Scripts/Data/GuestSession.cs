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
    /// Stores the one-time guest token. On the editor/desktop this uses the app's
    /// private PlayerPrefs store; the Android Keystore migration remains a
    /// documented security gap because no keystore plugin is installed.
    /// </summary>
    public static class GuestSession
    {
        private const string Key = "wayoverbedtime.guest.session.v1";

        public static GuestSessionData Load()
        {
            string json = PlayerPrefs.GetString(Key, string.Empty);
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
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(data ?? new GuestSessionData()));
            PlayerPrefs.Save();
        }

        public static void Clear()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }
    }
}
