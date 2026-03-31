using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Dz1HW
{
    public enum OrderStatus
    {
        [EnumMember(Value = "new")]
        New,

        [EnumMember(Value = "paid")]
        Paid,

        [EnumMember(Value = "shipped")]
        Shipped
    }

    public class OrderDto
    {
        [JsonPropertyName("order_id")]
        public int Id { get; set; }

        [JsonPropertyName("status")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public OrderStatus Status { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Comment { get; set; }

        [JsonExtensionData]
        public Dictionary<string, object>? Extra { get; set; }
    }
}
