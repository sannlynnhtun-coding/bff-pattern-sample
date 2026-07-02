using System.Text.Json;
using System.Text.Json.Nodes;

const int UserId = 42;
const string BffName = "Bff.Desktop";
const string BffBaseUrl = "http://localhost:5203";

using var http = new HttpClient { BaseAddress = new Uri(BffBaseUrl) };

try
{
    var json = await http.GetStringAsync($"/dashboard/{UserId}");
    var parsed = JsonNode.Parse(json);

    Console.WriteLine("Desktop console -> Desktop BFF");
    Console.WriteLine(parsed?.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
    return 0;
}
catch (HttpRequestException ex)
{
    Console.Error.WriteLine($"Could not reach {BffName} at {BffBaseUrl}. Start Services.Downstream and {BffName} first.");
    Console.Error.WriteLine(ex.Message);
    return 1;
}
