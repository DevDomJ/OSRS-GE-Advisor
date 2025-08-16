
namespace AdvisorAPI
{
	public class DataCacheService
	{
		// A private field to store the OSRS mapping data as a JSON string.
		private string? _osrsMappingData;

		/// <summary>
		/// Retrieves the cached OSRS mapping data.
		/// </summary>
		/// <returns>The cached data as a JSON string, or null if no data is available yet.</returns>
		public string? GetMappingData()
		{
			return _osrsMappingData;
		}

		/// <summary>
		/// Updates the cached OSRS mapping data.
		/// </summary>
		/// <param name="data">The JSON string of the mapping data to be stored.</param>
		public void SetMappingData(string data)
		{
			_osrsMappingData = data;
		}
	}
}