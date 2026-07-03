using Newtonsoft.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Translator
{
    public class TranslateService
    {
        private readonly IConfiguration _config;

        private static string key;
        private static string endpoint;
        private static string location;

        public TranslateService(IConfiguration config)
        {
            _config = config;
            key = _config["SubscriptionKey"];
            endpoint = _config["Endpoint"];
            location = _config["Region"];
        }

        public async Task<string> TranslateText(string text, string to)
        {
            string route = $"/translate?api-version=3.0&to={to}";
            object[] body = new object[] { new { Text = text } };
            var requestBody = JsonConvert.SerializeObject(body);

            using (var client = new HttpClient())
            using (var request = new HttpRequestMessage())
            {
                request.Method = HttpMethod.Post;
                request.RequestUri = new Uri(endpoint + route);
                request.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");
                request.Headers.Add("Ocp-Apim-Subscription-Key", key);
                request.Headers.Add("Ocp-Apim-Subscription-Region", location);

                HttpResponseMessage response = await client.SendAsync(request).ConfigureAwait(false);
                string result = await response.Content.ReadAsStringAsync();
                return result;
            }
        }
    }
}
