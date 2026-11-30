using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace WayOverBedtime.Data
{
    public sealed class ApiResult<T>
    {
        public bool Success;
        public long StatusCode;
        public T Value;
        public string ErrorCode;
        public string Message;
        public bool Retryable;
        public int RetryAfterSeconds;

        public static ApiResult<T> Ok(long statusCode, T value)
        {
            return new ApiResult<T>
            {
                Success = true,
                StatusCode = statusCode,
                Value = value
            };
        }

        public static ApiResult<T> Failure(long statusCode, string code, string message,
            bool retryable, int retryAfterSeconds = 0)
        {
            return new ApiResult<T>
            {
                Success = false,
                StatusCode = statusCode,
                ErrorCode = code,
                Message = message,
                Retryable = retryable,
                RetryAfterSeconds = retryAfterSeconds
            };
        }
    }

    /// <summary>
    /// C8 HTTP boundary. The caller owns the stable runId and explicit submit
    /// decision; this class only serialises requests and classifies responses.
    /// </summary>
    public sealed class LeaderboardClient
    {
        public const string ProductionBaseUrl = "https://wayoverbedtime-api.sliderboo.io.vn";

        private readonly string baseUrl;
        private readonly IApiTransport transport;

        public string BaseUrl => baseUrl;

        public LeaderboardClient(string baseUrl = ProductionBaseUrl, IApiTransport transport = null)
        {
            this.baseUrl = (baseUrl ?? ProductionBaseUrl).TrimEnd('/');
            this.transport = transport ?? new UnityApiTransport();
        }

        public IEnumerator RegisterGuest(string nickname, Action<ApiResult<GuestRegistrationResponse>> completed)
        {
            GuestNicknameRequest request = new GuestNicknameRequest { nickname = nickname };
            return SendJson(
                ApiHttpMethod.Post,
                "/v1/guests",
                JsonUtility.ToJson(request),
                null,
                false,
                completed);
        }

        public IEnumerator SubmitRun(RunSubmission submission, string bearerToken,
            Action<ApiResult<RunSubmitResponse>> completed)
        {
            if (submission == null || submission.mode != "Standard")
                return RejectPractice(completed);
            return SendJson(
                ApiHttpMethod.Post,
                "/v1/runs",
                JsonUtility.ToJson(submission),
                bearerToken,
                false,
                completed);
        }

        private static IEnumerator RejectPractice(Action<ApiResult<RunSubmitResponse>> completed)
        {
            completed(ApiResult<RunSubmitResponse>.Failure(0, "PRACTICE_NOT_RANKED", "Only Standard victories can be submitted.", false));
            yield break;
        }

        public IEnumerator FetchLeaderboard(int nightId, string rulesVersion, int limit,
            Action<ApiResult<LeaderboardResponse>> completed)
        {
            string path = "/v1/leaderboards?nightId=" + Mathf.Clamp(nightId, 1, 3)
                + "&rulesVersion=" + UnityWebRequest.EscapeURL(rulesVersion ?? "standard-v4")
                + "&limit=" + Mathf.Clamp(limit, 1, 20);
            return SendJson(ApiHttpMethod.Get, path, null, null, false, completed);
        }

        public IEnumerator DeleteGuest(string deletionId, string bearerToken,
            Action<ApiResult<bool>> completed)
        {
            DeletionRequest request = new DeletionRequest { deletionId = deletionId };
            return SendJson(
                ApiHttpMethod.Delete,
                "/v1/guests/me",
                JsonUtility.ToJson(request),
                bearerToken,
                true,
                completed);
        }

        private IEnumerator SendJson<T>(ApiHttpMethod method, string path, string json,
            string bearerToken, bool emptySuccess, Action<ApiResult<T>> completed)
        {
            ApiCall call = new ApiCall
            {
                Method = method,
                Url = baseUrl + path,
                JsonBody = json,
                BearerToken = bearerToken
            };

            yield return transport.Send(call, response =>
            {
                int retryAfter = 0;
                if (int.TryParse(response.RetryAfter, out int parsed))
                {
                    retryAfter = Mathf.Max(0, parsed);
                }

                if (response.StatusCode >= 200 && response.StatusCode < 300)
                {
                    if (emptySuccess && string.IsNullOrWhiteSpace(response.Body))
                    {
                        completed?.Invoke(ApiResult<T>.Ok(response.StatusCode, default));
                        return;
                    }

                    T value = default;
                    try
                    {
                        if (!string.IsNullOrWhiteSpace(response.Body))
                        {
                            value = JsonUtility.FromJson<T>(response.Body);
                        }
                    }
                    catch (Exception exception)
                    {
                        completed?.Invoke(ApiResult<T>.Failure(
                            response.StatusCode, "INVALID_RESPONSE", exception.Message, true));
                        return;
                    }

                    completed?.Invoke(ApiResult<T>.Ok(response.StatusCode, value));
                    return;
                }

                string code = response.StatusCode == 0 ? "NETWORK_ERROR" : "HTTP_" + response.StatusCode;
                string message = response.Error;
                bool retryable = response.StatusCode == 0
                    || response.StatusCode == 408
                    || response.StatusCode == 429
                    || response.StatusCode >= 500;

                if (!string.IsNullOrWhiteSpace(response.Body))
                {
                    try
                    {
                        ApiErrorEnvelope envelope = JsonUtility.FromJson<ApiErrorEnvelope>(response.Body);
                        if (envelope != null && envelope.error != null)
                        {
                            code = envelope.error.code;
                            message = envelope.error.message;
                            retryable = envelope.error.retryable || retryable;
                        }
                    }
                    catch (Exception)
                    {
                        // Keep the status/network fallback rather than exposing a parser error.
                    }
                }

                completed?.Invoke(ApiResult<T>.Failure(
                    response.StatusCode,
                    code,
                    string.IsNullOrWhiteSpace(message) ? "Request failed." : message,
                    retryable,
                    retryAfter));
            });
        }
    }
}
