using NSubstitute;

namespace SeleniumWithNUnit.Tests.MockedInput
{
    [TestFixture]
    public class MockAPITests
    {
        [Test]
        public void GetWelcomeMessage_ReturnsExpectedMessage()
        {
            // Arrange
            var mockApi = Substitute.For<Services.IAPIClient>();
            mockApi.GetUserName(1).Returns("MockUserCollin");

            var service = new Services.UserService(mockApi);

            // Act
            var result = service.GetWelcomeMessage(1);

            // Assert
            Assert.That(result, Is.EqualTo("Welcome, MockUserCollin"));
        }
    }
}
