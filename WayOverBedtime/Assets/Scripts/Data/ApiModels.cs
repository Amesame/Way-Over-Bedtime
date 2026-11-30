using System;

namespace WayOverBedtime.Data
{
    [Serializable]
    public sealed class GuestNicknameRequest
    {
        public string nickname;
    }

    [Serializable]
    public sealed class GuestRegistrationResponse
    {
        public string guestId;
        public string nickname;
        public string bearerToken;
    }

    [Serializable]
    public sealed class RunSubmission
    {
        public string runId;
        public int nightId;
        public string rulesVersion = "standard-v4";
        public string profileId = "standard-v4";
        public string mode = "Standard";
        public string outcome = "Victory";
        public long elapsedMs;
        public string minigameId;
        public int objectiveProgress;
        public int motherSurvivals;
        public int fatherSurvivals;
        public int shadowDefences;
    }

    [Serializable]
    public sealed class RunSubmitResponse
    {
        public string runId;
        public string status;
    }

    [Serializable]
    public sealed class LeaderboardEntry
    {
        public int rank;
        public string nickname;
        public long elapsedMs;
        public string runId;
    }

    [Serializable]
    public sealed class LeaderboardResponse
    {
        public int nightId;
        public string rulesVersion;
        public string fetchedAtUtc;
        public LeaderboardEntry[] entries;
    }

    [Serializable]
    public sealed class LeaderboardCache
    {
        public int nightId;
        public string rulesVersion;
        public string fetchedAtUtc;
        public LeaderboardEntry[] entries;
    }

    [Serializable]
    public sealed class PendingSubmission
    {
        public const string Pending = "Pending";
        public const string Sent = "Sent";
        public const string Rejected = "Rejected";

        public RunSubmission submission;
        public string status = Pending;
        public string rejectionCode;
        public string updatedAtUtc;
        public string guestId;
        public string retryNotBeforeUtc;
    }

    [Serializable]
    public sealed class DeletionRequest
    {
        public string deletionId;
    }

    [Serializable]
    public sealed class ApiErrorEnvelope
    {
        public ApiErrorBody error;
    }

    [Serializable]
    public sealed class ApiErrorBody
    {
        public string code;
        public string message;
        public bool retryable;
    }
}
