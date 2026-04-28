namespace SeleniumWithNUnit.Services
{
    //sample api client
    public class APIClient : IAPIClient
    {
        public string GetUserName(int userID)
        {
            //this is a real API call used in Prod. For this Mock example, I'm skipping the real API call.
            return "Realuser";
        }
    }
}
