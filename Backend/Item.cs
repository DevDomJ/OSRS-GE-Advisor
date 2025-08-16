using System.Text.Json;
using System.Text.Json.Serialization;

namespace AdvisorAPI
{
	public class Item
	{
		public static List<Item> Items { get; } = new List<Item>();

		[JsonPropertyName("examine")]
		public required string ExamineText { get; set; }

		[JsonPropertyName("id")]
		public int ItemId { get; set; }

		[JsonPropertyName("members")]
		public bool IsMembersOnly { get; set; }

		[JsonPropertyName("lowAlch")]
		public int LowAlchValue { get; set; }

		[JsonPropertyName("limit")]
		public int BuyLimit { get; set; }

		[JsonPropertyName("value")]
		public int ShopValue { get; set; }

		[JsonPropertyName("highAlch")]
		public int HighAlchValue { get; set; }

		[JsonPropertyName("icon")]
		public required string Icon { get; set; }

		[JsonPropertyName("name")]
		public required string ItemName { get; set; }

		public static Item FromJson(string json)
		{
			var item = JsonSerializer.Deserialize<Item>(json, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});
			if (item == null)
				throw new JsonException("Deserialization returned null. Check input JSON.");
			return item;
		}

		private static void AddItem(Item item)
		{
			if (item == null)
				throw new ArgumentNullException(nameof(item), "Item cannot be null.");
			Items.Add(item);
		}

		public static void InitializeItemsFromApiJson(string jsonString)
		{
			try
			{
				var items = JsonSerializer.Deserialize<List<Item>>(jsonString, new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true
				});
				if (items == null)
				{
					throw new JsonException("Deserialization returned null. Check input JSON.");
				}
				foreach (var item in items)
				{
					AddItem(item);
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error fetching mapping: {ex.Message}");
			}
		}
	}
}