using System;
namespace SeleniumWithNUnit.Services
{
    public class UserService
    {
        private readonly IAPIClient _apiClient;

        public UserService(IAPIClient apiClient)
        {
            _apiClient = apiClient;
        }

        public string GetWelcomeMessage(int userId)
        {
            var name = _apiClient.GetUserName(userId);
            return $"Welcome, {name}";
        }
    }
}
