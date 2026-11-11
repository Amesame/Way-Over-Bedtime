using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using WayOverBedtime.Data;

public class LeaderboardClientTests
{
    [UnityTest]
    public IEnumerator RegisterGuestSerialisesNicknameAndParsesToken()
    {
        FakeTransport transport = new FakeTransport
        {
            Response = new ApiTransportResponse
            {
                StatusCode = 201,
                Body = "{\"guestId\":\"g-1\",\"nickname\":\"MoonRabbit\",\"bearerToken\":\"secret-token\"}"
            }
        };
        LeaderboardClient client = new LeaderboardClient("https://example.test", transport);
        ApiResult<GuestRegistrationResponse> result = null;

        yield return client.RegisterGuest("MoonRabbit", value => result = value);

        Assert.AreEqual(ApiHttpMethod.Post, transport.LastCall.Method);
        Assert.AreEqual("https://example.test/v1/guests", transport.LastCall.Url);
        StringAssert.Contains("\"nickname\":\"MoonRabbit\"", transport.LastCall.JsonBody);
        Assert.IsTrue(result.Success);
        Assert.AreEqual("secret-token", result.Value.bearerToken);
    }

    [UnityTest]
    public IEnumerator SubmitRunUsesBearerAndStableRunId()
    {
        FakeTransport transport = new FakeTransport
        {
            Response = new ApiTransportResponse
            {
                StatusCode = 201,
                Body = "{\"runId\":\"run-1\",\"status\":\"accepted\"}"
            }
        };
        LeaderboardClient client = new LeaderboardClient("https://example.test/", transport);
        ApiResult<RunSubmitResponse> result = null;
        RunSubmission submission = new RunSubmission
        {
            runId = "run-1",
            nightId = 3,
            elapsedMs = 234000,
            minigameId = "LaneRunner",
            objectiveProgress = 50
        };

        yield return client.SubmitRun(submission, "token-123", value => result = value);

        Assert.AreEqual(ApiHttpMethod.Post, transport.LastCall.Method);
        Assert.AreEqual("https://example.test/v1/runs", transport.LastCall.Url);
        Assert.AreEqual("token-123", transport.LastCall.BearerToken);
        StringAssert.Contains("\"runId\":\"run-1\"", transport.LastCall.JsonBody);
        Assert.IsTrue(result.Success);
        Assert.AreEqual("accepted", result.Value.status);
    }

    [UnityTest]
    public IEnumerator RejectedResponseExposesStableErrorCode()
    {
        FakeTransport transport = new FakeTransport
        {
            Response = new ApiTransportResponse
            {
                StatusCode = 422,
                Body = "{\"error\":{\"code\":\"OBJECTIVE_MISMATCH\",\"message\":\"Check this night's objective.\",\"retryable\":false}}"
            }
        };
        LeaderboardClient client = new LeaderboardClient("https://example.test", transport);
        ApiResult<RunSubmitResponse> result = null;

        yield return client.SubmitRun(new RunSubmission { runId = "run-2" }, "token", value => result = value);

        Assert.IsFalse(result.Success);
        Assert.AreEqual("OBJECTIVE_MISMATCH", result.ErrorCode);
        Assert.IsFalse(result.Retryable);
    }

    [UnityTest]
    public IEnumerator DeleteGuestTreatsEmpty204AsSuccess()
    {
        FakeTransport transport = new FakeTransport
        {
            Response = new ApiTransportResponse { StatusCode = 204, Body = string.Empty }
        };
        LeaderboardClient client = new LeaderboardClient("https://example.test", transport);
        ApiResult<bool> result = null;

        yield return client.DeleteGuest("deletion-1", "token", value => result = value);

        Assert.AreEqual(ApiHttpMethod.Delete, transport.LastCall.Method);
        Assert.AreEqual("https://example.test/v1/guests/me", transport.LastCall.Url);
        Assert.IsTrue(result.Success);
    }

    [UnityTest]
    public IEnumerator NetworkFailureIsRetryable()
    {
        FakeTransport transport = new FakeTransport
        {
            Response = new ApiTransportResponse { StatusCode = 0, Error = "timeout" }
        };
        LeaderboardClient client = new LeaderboardClient("https://example.test", transport);
        ApiResult<LeaderboardResponse> result = null;

        yield return client.FetchLeaderboard(3, "standard-v4", 20, value => result = value);

        Assert.IsFalse(result.Success);
        Assert.AreEqual("NETWORK_ERROR", result.ErrorCode);
        Assert.IsTrue(result.Retryable);
    }

    private sealed class FakeTransport : IApiTransport
    {
        public ApiCall LastCall;
        public ApiTransportResponse Response;

        public IEnumerator Send(ApiCall call, Action<ApiTransportResponse> completed)
        {
            LastCall = call;
            completed?.Invoke(Response);
            yield break;
        }
    }
}
