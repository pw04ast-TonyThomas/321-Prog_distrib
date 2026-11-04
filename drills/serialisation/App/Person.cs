using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace App
{
    public class Person
    {
        public string Name { get; set; } = "";
        public DateTime Birthday { get; set; }
        public float Money { get; set; }

        public Person() { }

        public Person(string name, DateTime birthday, float money)
        {
            Name = name;
            Birthday = birthday;
            Money = money;
        }

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        public string Export()
        {
            return JsonSerializer.Serialize(this, _jsonOptions);
        }

        public static Person Make(string json)
        {
            return JsonSerializer.Deserialize<Person>(json);
        }
    }
}
