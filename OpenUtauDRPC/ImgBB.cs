using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace OpenUtauDRPC {

    public static class ImgBB {

        private const string ImgBBPublicApi = "https://imgbb.com/json";
        private const string ImgBBPrivateApi = "https://api.imgbb.com/1/upload";

        public static readonly HttpClient Client = new() {
            Timeout = TimeSpan.FromSeconds(10)
        };

        public static async Task<string> Upload(Stream stream, CancellationToken ct = default) {
            ct.ThrowIfCancellationRequested();

            if (stream.CanSeek) {
                stream.Position = 0;
            }

            using var formContent = new MultipartFormDataContent();

            var streamContent = new StreamContent(stream);
            streamContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

            HttpResponseMessage response;

            if (Preferences.Default.UseImgBBApiKey) {
                formContent.Add(streamContent, "image", "image.png");
                formContent.Add(new StringContent(Preferences.Default.ImgBBApiKey), "key");
                response = await Client.PostAsync(ImgBBPrivateApi, formContent, ct);
            } else {
                formContent.Add(streamContent, "source", "image.png");
                formContent.Add(new StringContent("file"), "type");
                formContent.Add(new StringContent("upload"), "action");
                response = await Client.PostAsync(ImgBBPublicApi, formContent, ct);
            }

            using (response) {
                response.EnsureSuccessStatusCode();

                ImgBBObject? responseBody = await response.Content.ReadFromJsonAsync<ImgBBObject>(ct);
                var responseUrl = responseBody?.Data?.Image?.Url;

                return responseUrl ?? string.Empty;
            }
        }

        public class ImgBBObject {
            public ImgBBData? Data { get; set; }
            public ImgBBData? Image {
                set => Data ??= value;
            }
        }

        public class ImgBBData {
            public ImgBBImage? Image { get; set; }
        }

        public class ImgBBImage {
            public string Url { get; set; } = string.Empty;
        }
    }

}