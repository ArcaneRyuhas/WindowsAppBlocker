using System.IO;
using System.Text.Json;
using AppBlocker.Service.Domain;

namespace AppBlocker.Service.Infrastructure;

public class jsonReader() 
{
    public List<BlockedApplication> readJsonFile(string path) 
    {
        List <BlockedApplication>  blockedApps = new List<BlockedApplication>();
        
        string jsonFilePath = path;

        try
        {
            string jsonString = File.ReadAllText(jsonFilePath);

            blockedApps = JsonSerializer.Deserialize<List<BlockedApplication>>(jsonString);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("The file was not found");
        }
        catch (JsonException)
        {
            Console.WriteLine("JsonException");
        }

        return blockedApps;
    }
}



