using RestSharp;

namespace SeleniumWithNUnit.Tests.API
{
    public abstract class BaseAPITest
    {
        protected RestClient client;

        [SetUp]
        public void SetUp()
        {
            client = new RestClient("https://api.practicesoftwaretesting.com/");
        }

        [TearDown]
        public void TearDown()
        {
            client?.Dispose();
        }
    }
}
