using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using System.Net.Http;

namespace AdvisorAPI.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class PricesController : ControllerBase
	{
		private readonly DataCacheService _cacheService;
		private readonly OsrsPriceApiService _priceApiService;

		public PricesController(DataCacheService cacheService, OsrsPriceApiService priceApiService)
		{
			_cacheService = cacheService;
			_priceApiService = priceApiService;
		}

		[HttpGet("{itemId}")]
		public async Task<IActionResult> GetPrice(int itemId)
		{
			var cachedPrice = _cacheService.GetPrice(itemId);

			if (cachedPrice != null)
			{
				Console.WriteLine($"Price for item {itemId} found in cache.");
				return Ok(cachedPrice);
			}

			// If the price is not in the cache, fetch it live from the API.
			Console.WriteLine($"Price for item {itemId} not in cache. Fetching from API...");
			try
			{
				var apiResponse = await _priceApiService.FetchPriceForIdAsync(itemId);

				// You would extract the price from the response and save it to the cache here.
				// ...

				return Ok(apiResponse);
			}
			catch (HttpRequestException e)
			{
				Console.WriteLine($"Error fetching price for item {itemId}: {e.Message}");
				return StatusCode(503, "Service temporarily unavailable. Could not fetch live price.");
			}
		}
	}
}