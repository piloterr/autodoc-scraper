// Autodoc Product Related API – C# example (.NET 6+, top-level statements)
// Usage: dotnet new console -n Piloterr && copy this file to Program.cs
//        PILOTERR_API_KEY=your-key dotnet run
using System.Text.Json;

var apiKey = Environment.GetEnvironmentVariable("PILOTERR_API_KEY")
    ?? throw new InvalidOperationException("Set PILOTERR_API_KEY");

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(120) };
http.DefaultRequestHeaders.Add("x-api-key", apiKey);

var query =
    "query=" + Uri.EscapeDataString("https://www.auto-doc.fr/ridex/7999541") + "&" +
    "maker_id=" + Uri.EscapeDataString("93") + "&" +
    "vehicle_type=" + Uri.EscapeDataString("YOUR_VALUE") + "&" +
    "maker_name=" + Uri.EscapeDataString("RENAULT") + "&" +
    "product_id=" + Uri.EscapeDataString("7999541");

var response = await http.GetAsync("https://api.piloterr.com/v2/autodoc/product/related?" + query);
var body = await response.Content.ReadAsStringAsync();
if (!response.IsSuccessStatusCode)
{
    Console.Error.WriteLine($"Piloterr error {(int)response.StatusCode}: {body}");
    return;
}

using var doc = JsonDocument.Parse(body);
Console.WriteLine(JsonSerializer.Serialize(doc, new JsonSerializerOptions { WriteIndented = true }));
