
using Newtonsoft.Json.Linq;

namespace CShaprLearning.Utilities;

public class JsonReaderFile
{
    public JsonReaderFile()
    {

    }
    public String extractData(String tokenNname)
    {
        var myJsonString = File.ReadAllText("C:\\Users\\61086862\\CSharpLearning\\Utilities\\testdata.json"); //Read data from Json File
        var jsonObject = JToken.Parse(myJsonString); // Parse readed file
        String tokenValue = jsonObject.SelectToken(tokenNname).Value<String>();//read username value from pased filed
        Console.WriteLine("username is: " + tokenValue);
        return tokenValue;

    }

    public  String[] extractDataArray(String tokenNname)
    {
        var myJsonString = File.ReadAllText("C:\\Users\\61086862\\CSharpLearning\\Utilities\\testdata.json"); //Read data from Json File
        var jsonObject = JToken.Parse(myJsonString); // Parse readed file
        List<String> producList = jsonObject.SelectTokens(tokenNname).Values<String>().ToList();//List of Array
        return producList.ToArray(); // conveting List into String array
        
   }
}