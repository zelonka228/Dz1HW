using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Dz1HW
{
    class Program
    {
        static void Main(string[] args)
        {

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Converters = { new JsonStringEnumConverter() }
            };


            string jsonA = @"{
                ""order_id"": 101,
                ""status"": ""new""
            }";

            string jsonB = @"{
                ""order_id"": 202,
                ""status"": ""paid"",
                ""tracking_code"": ""Track0345"",
                ""priority"": ""high""
            }";

            Console.WriteLine("Вхідний JSON A");
            Console.WriteLine(jsonA);
            Console.WriteLine("Вхідний JSON B");
            Console.WriteLine(jsonB);


            var orderA = JsonSerializer.Deserialize<OrderDto>(jsonA, options);
            var orderB = JsonSerializer.Deserialize<OrderDto>(jsonB, options);


            Console.WriteLine("\nРезультат десеріалізації (Order A)");
            PrintOrder(orderA);

            Console.WriteLine("\nРезультат десеріалізації (Order B)");
            PrintOrder(orderB);

            string serializedA = JsonSerializer.Serialize(orderA, options);
            string serializedB = JsonSerializer.Serialize(orderB, options);

            Console.WriteLine("\nСеріалізація назад (Order A)");
            Console.WriteLine(serializedA);

            Console.WriteLine("\nСеріалізація назад (Order B)");
            Console.WriteLine(serializedB);
        }

        static void PrintOrder(OrderDto order)
        {
            Console.WriteLine($"Id: {order.Id}");
            Console.WriteLine($"Status: {order.Status}");
            Console.WriteLine($"Comment: {(order.Comment ?? "null")}");
            if (order.Extra != null && order.Extra.Count > 0)
            {
                Console.WriteLine("Extra поля:");
                foreach (var kv in order.Extra)
                    Console.WriteLine($" {kv.Key}: {kv.Value}");
            }
            else
            {
                Console.WriteLine("Extra поля відсутні.");
            }
        }
    }
}
