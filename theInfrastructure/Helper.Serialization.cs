using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace theInfrastructure
{
    public static partial class Helper
    {
        // JSON Serialization 
        public static readonly JsonSerializerOptions JsonListBoxOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            IncludeFields = true
        };
        public static readonly JsonSerializerOptions JsonOption = new JsonSerializerOptions
        {
            WriteIndented = false,
            PropertyNameCaseInsensitive = true // Ignoriert Groß-/Kleinschreibung beim Deserialisieren
        };


        public static string Serialize<T>(T obj)
        {
            if (obj == null)
                return string.Empty;
            return JsonSerializer.Serialize(obj, JsonOption);
        }
        public static T? Deserialize<T>(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return default;
            return JsonSerializer.Deserialize<T>(json, JsonOption);
        }

        public static string ToJson(this List<string> items)
        {
            return JsonSerializer.Serialize(items);
        }

        public static List<string> FromJson(this string json)
        {
            return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
        }


    }
}
