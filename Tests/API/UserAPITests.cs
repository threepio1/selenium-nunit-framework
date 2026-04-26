using RestSharp;
using System.Net;
using System.Text.Json;

namespace SeleniumWithNUnit.Tests.API
{
    [TestFixture]
    public class UserApiTests : BaseAPITest
    {
        [Test]
        [TestCaseSource(typeof(LoginTestData), nameof(LoginTestData.FromJson))]
        public void UserLogin(string username, string role, string email, string password, string expected)
        {
            // Arrange
            var request = new RestRequest("/users/login", Method.Post);

            var requestBody = new
            {
                email = email,
                password = password
            };
            request.AddHeader("Accept", "application/json");
            request.AddJsonBody(requestBody);

            // Act
            var response = client.Execute(request);
            
            var json = JsonSerializer.Deserialize<JsonElement>(response.Content);

            if (expected == "success")
            {
                // Assert - Status Code
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                // Assert - Response Body
                Assert.That(json.GetProperty("access_token").GetString(), Is.Not.Null);
                Assert.That(json.GetProperty("token_type").GetString(), Is.EqualTo("bearer"));
                Assert.That(json.GetProperty("expires_in").GetInt32, Is.EqualTo(300));
            }
            else
            {
                // Assert - Status Code
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
                // Assert - Response Body               
                Assert.That(json.GetProperty("error").GetString(), Is.EqualTo("Unauthorized"));
            }
        }
    }
}
