using Microsoft.AspNetCore.Mvc;

namespace AdvisorAPI.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class MappingController : ControllerBase
	{
		private readonly DataCacheService _cacheService;

		public MappingController(DataCacheService cacheService)
		{
			_cacheService = cacheService;
		}

		[HttpGet]
		public IActionResult GetMapping()
		{
			var mappingData = _cacheService.GetMappingData();
			if (string.IsNullOrEmpty(mappingData))
			{
				return NotFound("Mapping data not yet available. Please try again in a few moments.");
			}
			return Content(mappingData, "application/json");
		}
	}
}