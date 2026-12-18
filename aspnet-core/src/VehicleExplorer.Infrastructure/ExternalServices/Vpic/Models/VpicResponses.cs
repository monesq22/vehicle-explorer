using System.Text.Json.Serialization;

namespace VehicleExplorer.Infrastructure.ExternalServices.Vpic.Models
{
    // Raw vPIC response shapes. They never leave Infrastructure: the queries translate them into domain entities.

    public class VpicResponse<T>
    {
        [JsonPropertyName("Count")]
        public int Count { get; set; }

        [JsonPropertyName("Message")]
        public string? Message { get; set; }

        [JsonPropertyName("Results")]
        public List<T>? Results { get; set; }
    }

    public class VpicMakeItem
    {
        [JsonPropertyName("Make_ID")]
        public int MakeId { get; set; }

        [JsonPropertyName("Make_Name")]
        public string? MakeName { get; set; }
    }

    public class VpicVehicleTypeItem
    {
        [JsonPropertyName("VehicleTypeId")]
        public int VehicleTypeId { get; set; }

        [JsonPropertyName("VehicleTypeName")]
        public string? VehicleTypeName { get; set; }
    }

    public class VpicModelItem
    {
        [JsonPropertyName("Make_ID")]
        public int MakeId { get; set; }

        [JsonPropertyName("Model_ID")]
        public int ModelId { get; set; }

        [JsonPropertyName("Model_Name")]
        public string? ModelName { get; set; }

        /// <summary>Only returned when the request was filtered by vehicle type.</summary>
        [JsonPropertyName("VehicleTypeName")]
        public string? VehicleTypeName { get; set; }
    }
}
