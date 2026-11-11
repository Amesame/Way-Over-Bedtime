using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace WayOverBedtime.Data
{
    public enum ApiHttpMethod
    {
        Get,
        Post,
        Delete
    }

    public sealed class ApiCall
    {
        public ApiHttpMethod Method;
        public string Url;
        public string JsonBody;
        public string BearerToken;
    }

    public sealed class ApiTransportResponse
    {
        public long StatusCode;
        public string Body;
        public string Error;
        public string RetryAfter;
    }

    public interface IApiTransport
    {
        IEnumerator Send(ApiCall call, Action<ApiTransportResponse> completed);
    }

    /// <summary>
    /// Five-second UnityWebRequest transport. It never throws on HTTP/network
    /// failures; the client maps the status and error into a submitted/rejected/
    /// pending result.
    /// </summary>
    public sealed class UnityApiTransport : IApiTransport
    {
        public const int TimeoutSeconds = 5;

        public IEnumerator Send(ApiCall call, Action<ApiTransportResponse> completed)
        {
            string method = call.Method == ApiHttpMethod.Get
                ? UnityWebRequest.kHttpVerbGET
                : call.Method == ApiHttpMethod.Post
                    ? UnityWebRequest.kHttpVerbPOST
                    : UnityWebRequest.kHttpVerbDELETE;

            using (UnityWebRequest request = new UnityWebRequest(call.Url, method))
            {
                if (call.JsonBody != null)
                {
                    request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(call.JsonBody));
                    request.SetRequestHeader("Content-Type", "application/json");
                }

                if (!string.IsNullOrEmpty(call.BearerToken))
                {
                    request.SetRequestHeader("Authorization", "Bearer " + call.BearerToken);
                }

                request.downloadHandler = new DownloadHandlerBuffer();
                request.timeout = TimeoutSeconds;

                yield return request.SendWebRequest();

                completed?.Invoke(new ApiTransportResponse
                {
                    StatusCode = request.responseCode,
                    Body = request.downloadHandler != null ? request.downloadHandler.text : null,
                    Error = request.error,
                    RetryAfter = request.GetResponseHeader("Retry-After")
                });
            }
        }
    }
}
