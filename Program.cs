using System;
using System.IO;
using System.Text.Json;
using System.Xml.Serialization;

// 1) User-defined class with 3 properties
[XmlRoot("Customer")]
public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public DateTime JoinedOn { get; set; }

    // Parameterless ctor required by XmlSerializer
    public Customer() { }
}

namespace mssa_10._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var customer = new Customer
            {
                Id = 42,
                Name = "Andy lace",
                JoinedOn = new DateTime(2025, 9, 1, 0, 0, 0, DateTimeKind.Utc)
            };

            // 2) Serialize to XML
            string xml = ToXml(customer);
            Console.WriteLine("=== XML ===");
            Console.WriteLine(xml);

            // 3) Serialize to JSON
            string json = ToJson(customer);
            Console.WriteLine("\n=== JSON ===");
            Console.WriteLine(json);

            // 4) Deserialize from XML
            var fromXml = FromXml<Customer>(xml);
            Console.WriteLine($"\nRound-trip (XML): Id={fromXml.Id}, Name={fromXml.Name}, JoinedOn={fromXml.JoinedOn:o}");

            // 5) Deserialize from JSON
            var fromJson = FromJson<Customer>(json);
            Console.WriteLine($"Round-trip (JSON): Id={fromJson.Id}, Name={fromJson.Name}, JoinedOn={fromJson.JoinedOn:o}");
        }

        // Helpers: XML
        public static string ToXml<T>(T obj)
        {
            var serializer = new XmlSerializer(typeof(T));
            using var sw = new StringWriter();
            serializer.Serialize(sw, obj);
            return sw.ToString();
        }

        public static T FromXml<T>(string xml)
        {
            var serializer = new XmlSerializer(typeof(T));
            using var sr = new StringReader(xml);
            return (T)serializer.Deserialize(sr)!;
        }

        // Helpers: JSON (System.Text.Json)
        public static string ToJson<T>(T obj) =>
            JsonSerializer.Serialize(obj, new JsonSerializerOptions { WriteIndented = true });

        public static T FromJson<T>(string json) =>
            JsonSerializer.Deserialize<T>(json)!;
    }
}
