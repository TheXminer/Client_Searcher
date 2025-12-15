using Newtonsoft.Json;
using System.Net.Http.Json;
using HttpClient = System.Net.Http.HttpClient;
const string url = "http://localhost:8000";

void SendGetSearchPhraseRequest(HttpClient client)
{
    Console.WriteLine("Enter text to search");
    var phrase = Console.ReadLine();
    var response = client.GetAsync($"{url}/search?phrase={phrase}").Result;
    var content = response.Content.ReadAsStringAsync().Result;
    Console.WriteLine("File List Response:");
    var searchResponse = JsonConvert.DeserializeObject<SearchPhraseResponse>(content);
    searchResponse.printResponse();
}

void SendGetFileTextRequest(HttpClient client)
{
    Console.WriteLine("Enter the filename to retrieve:");
    var filename = Console.ReadLine();
    var response = client.GetAsync($"{url}/file?id={filename}").Result;
    var content = response.Content.ReadAsStringAsync().Result;
    Console.WriteLine("File Text Response:");
    Console.WriteLine(content);
}

void SendPostRequest(HttpClient client)
{
    Console.WriteLine("Enter data to send in POST request:");
    AddFileRequest fileData;
    try
    {   
        fileData = new AddFileRequest();
        fileData.EnterData();
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Input Error: {ex.Message}");
        return;
    }
    var jsonContent = JsonConvert.SerializeObject(fileData);
    var httpContent = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");
    var response = client.PostAsync($"{url}/addfile", httpContent).Result;
    var responseContent = response.Content.ReadAsStringAsync().Result;
    Console.WriteLine("POST Response:");
    Console.WriteLine(responseContent);
}
while (true)
{
    Console.WriteLine("Select an option:");
    Console.WriteLine("1. Send GET search phrase request");
    Console.WriteLine("2. Send Get file text request");
    Console.WriteLine("3. Send POST request");
    Console.WriteLine("4. Exit");

    var choice = Console.ReadLine();
    using var client = new HttpClient();

    switch(choice)
    {
        case "1":
            SendGetSearchPhraseRequest(client);
            break;
        case "2":
            SendGetFileTextRequest(client);
            break;
        case "3":
            SendPostRequest(client);
            break;
        case "4":
            return;
        default:
            Console.WriteLine("Invalid choice. Please try again.");
            break;
    }
    Console.WriteLine("\n\n");
}
struct AddFileRequest
{
    public string filename { get; set; }
    public string content { get; set; }

    void Validate()
    {
        if (string.IsNullOrWhiteSpace(filename))
        {
            throw new ArgumentException("Filename cannot be null or empty.");
        }
        if (content == null)
        {
            throw new ArgumentException("Content cannot be null.");
        }
    }

    public void EnterData()
    {
        Console.WriteLine("Enter filename:");
        filename = Console.ReadLine();
        Console.WriteLine("Enter content:");
        content = Console.ReadLine();
        Validate();
    }
};
struct SearchedFile
{
    [JsonProperty("filename")]
    public string filename { get; set; }
    [JsonProperty("fileid")]
    public int fileID { get; set; }
    [JsonProperty("textpart")]
    public string phrase { get; set; }
    public SearchedFile(string filename, int fileID, string lineText)
    {
        this.filename = filename;
        this.fileID = fileID;
        this.phrase = lineText;
    }

    public void printSearchedFile()
    {
        Console.WriteLine($"Filename: {filename}, FileID: {fileID}, LineText: {phrase}");
    }
}
struct SearchPhraseResponse
{
    [JsonProperty("results")]
    List<SearchedFile> files { get; set; }
    public SearchPhraseResponse(List<SearchedFile> files)
    {
        this.files = files;
    }
    public void printResponse()
    {
        Console.WriteLine("Search Phrase Response:");
        Console.WriteLine("Total Files Found: " + files.Count);
        foreach (var file in files)
        {
            file.printSearchedFile();
        }

        Console.WriteLine("----------------------------");
    }
}