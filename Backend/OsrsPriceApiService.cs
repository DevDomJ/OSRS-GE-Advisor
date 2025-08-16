using System.Net.Http;
using System.Threading.Tasks;

public class OsrsPriceApiService
{
	private readonly HttpClient _client;
	private const string BaseUrl = "https://prices.runescape.wiki/api/v1/osrs/";

	public OsrsPriceApiService(IHttpClientFactory httpClientFactory)
	{
		_client = httpClientFactory.CreateClient();
		_client.DefaultRequestHeaders.Add("User-Agent", "Doms OSRS GE Advisor");
	}

	public async Task<string> FetchAllPricesAsync()
	{
		var url = BaseUrl + "latest";
		var response = await _client.GetAsync(url);
		response.EnsureSuccessStatusCode();

		return await response.Content.ReadAsStringAsync();
	}

	public async Task<string> FetchPriceForIdAsync(int itemId)
	{
		var url = BaseUrl + $"latest?id={itemId}";
		var response = await _client.GetAsync(url);
		response.EnsureSuccessStatusCode();

		return await response.Content.ReadAsStringAsync();
	}
}