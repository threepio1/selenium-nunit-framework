namespace SeleniumWithNUnit.Services
{
    //sample api client
    public class APIClient : IAPIClient
    {
        public string GetUserName(int userID)
        {
            //skip the real api call for now. 
            return "Realuser";
        }
    }
}
