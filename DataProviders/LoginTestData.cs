using System.Text.Json;
using SeleniumWithNUnit.DataProviders;

public static class LoginTestData
{
    public static IEnumerable<TestCaseData> FromJson()
    {
        //For this to work, make sure json file is set to copy to output directory (file.json -> Properties -> Copy if newer)
        var path = Path.Combine(
            TestContext.CurrentContext.TestDirectory,
            "TestData",
            "ToolShopUsers.json");

        var json = File.ReadAllText(path);

        var data = JsonSerializer.Deserialize<List<LoginData>>(json);

        foreach (var item in data)
        {
            yield return new TestCaseData(item.Username, item.Role, item.Email, item.Password, item.Expected);
                //.SetName($"Login: {item.Username} => {item.Expected}");  //this will list every object in the list as a separate test in Test Explorer (ex. Bob Smith => success)
        }
    }
}


