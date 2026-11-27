using AngleSharp.Html.Parser;

namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

public sealed class Visitor(HttpClient client)
{
    public async Task<ProductSelection> BrowseProducts()
    {
        using var response = await client.GetAsync("/");
        response.EnsureSuccessStatusCode();
        var document = await new HtmlParser().ParseDocumentAsync(await response.Content.ReadAsStringAsync());
        return new ProductSelection(document);
    }
}
