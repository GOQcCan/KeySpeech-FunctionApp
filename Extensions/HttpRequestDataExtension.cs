using Microsoft.AspNetCore.Http;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;

namespace KeySpeech.FunctionApp.Extensions
{
    internal static class HttpRequestDataExtension
    {
        public static async Task<HttpResponseData> OkResponseAsync(this HttpRequestData req, object data)
        {
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(data);
            return response;
        }

        public static async Task<HttpResponseData> CreatedResponseAsync(this HttpRequestData req, object data)
        {
            var response = req.CreateResponse(HttpStatusCode.Created);
            await response.WriteAsJsonAsync(data);
            return response;
        }

        public static async Task<HttpResponseData> BadRequestResponseAsync(this HttpRequestData req, string data)
        {
            var response = req.CreateResponse(HttpStatusCode.BadRequest);
            await response.WriteStringAsync(data);
            return response;
        }
    }
}
