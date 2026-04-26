using System.Text.Json.Serialization;

namespace SeleniumWithNUnit.DataProviders
{
    public class LoginData
    {
        [JsonPropertyName("username")]
        public string Username { get; set; }

        [JsonPropertyName("role")]
        public string Role { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("password")]
        public string Password { get; set; }

        [JsonPropertyName("expected")]
        public string Expected { get; set; }
    }
}
