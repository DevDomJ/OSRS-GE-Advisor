using Microsoft.Extensions.Hosting;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace AdvisorAPI
{
    public class DataCacheInitializer : IHostedService
    {
        private readonly DataCacheService _cacheService;
        private readonly HttpClient _client;
        private readonly OsrsPriceApiService _priceApiService;

        public DataCacheInitializer(DataCacheService cacheService, IHttpClientFactory httpClientFactory, OsrsPriceApiService priceApiService)
        {
            _cacheService = cacheService;
            _client = httpClientFactory.CreateClient();
            _client.DefaultRequestHeaders.Add("User-Agent", "Doms OSRS GE Advisor - @dom_the_dev on Discord");
            _priceApiService = priceApiService;
        }

        // Called when the application starts.
        public async Task StartAsync(CancellationToken cancellationToken)
        {

            Console.WriteLine("Fetching initial OSRS mapping data...");

            try
            {
                var url = "https://prices.runescape.wiki/api/v1/osrs/mapping";
                var response = await _client.GetAsync(url, cancellationToken);
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                _cacheService.SetMappingData(content);
                Console.WriteLine("OSRS mapping data has been cached successfully.");
                Item.InitializeItemsFromApiJson(content);
                Console.WriteLine("OSRS items have been initialized from the cached data.");
                if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
                {
                    Console.WriteLine("--- DEVELOPMENT-MODE: DISPLAYING FIRST 100 ITEMS ---");
                    var items = Item.Items.Take(100);
                    foreach (var item in items)
                    {
                        Console.WriteLine($"Item ID: {item.ItemId}, Name: {item.ItemName}, Examine: {item.ExamineText}");
                    }
                }
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine($"Error fetching data from OSRS Wiki API: {e.Message}");
            }

            try
            {
                await _priceApiService.FetchAllPricesAsync();
                Console.WriteLine("All prices fetched successfully.");
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine($"Error fetching prices from OSRS Wiki API: {e.Message}");
            }
        }

        // Called when the application stops.
        public Task StopAsync(CancellationToken cancellationToken)
        {
            Console.WriteLine("OSRS data cache initializer is shutting down.");
            return Task.CompletedTask;
        }
    }
}