using NSubstitute;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace SeleniumWithNUnit.Tests.MockedInput
{
    [TestFixture]
    public class MockAPITests
    {
        Services.IAPIClient mockApi;
        Services.UserService mockUserService;

        [SetUp]
        public void Setup()
        {
            mockApi = Substitute.For<Services.IAPIClient>();
            mockUserService = new Services.UserService(mockApi);
        }

        [Test]
        public void GetWelcomeMessage_ReturnsExpectedMessage()
        {
            // Arrange
            mockApi.GetUserName(1).Returns("MockUserCollin");

            // Act
            var result = mockUserService.GetWelcomeMessage(1);

            // Assert
            Assert.That(result, Is.EqualTo("Welcome, MockUserCollin"));
        }
    }
}
