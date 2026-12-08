using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;
using System.Text;

namespace theInfrastructure
{
    public class InstanceProperties
    {
        // Properties 
        public List<ItemProperty> Properties { get; set; } = new List<ItemProperty>();

        [NotMapped]
        public string this[string propertyName]
        {
            get
            {
                if (string.IsNullOrEmpty(propertyName))
                    return string.Empty;

                // 1. Suche nach existierendem Property-Eintrag
                ItemProperty prop = Properties.Find(p =>
                    p?.Property != null &&
                    p.Property.Equals(propertyName, StringComparison.OrdinalIgnoreCase));

                // 2. Wenn Wert vorhanden und nicht leer/null ist, diesen zurückgeben
                if (prop != null && !string.IsNullOrEmpty(prop.Value))
                {
                    return prop.Value;
                }

                // 3. Fallback auf den vordefinierten Default-Wert (O/1) Nachschlagezeit)
                if (Helper.GetPropertyDefaultValues().TryGetValue(propertyName, out string defaultValue))
                {
                    return defaultValue;
                }

                return string.Empty;
            }
            set
            {
                if (string.IsNullOrEmpty(propertyName))
                    return;

                var existing = Properties.Find(p =>
                    p.Property != null &&
                    p.Property.Equals(propertyName, StringComparison.OrdinalIgnoreCase));

                if (existing != null)
                {
                    existing.Value = value;
                }
                else
                {
                    Properties.Add(new ItemProperty { Property = propertyName, Value = value });
                }
            }
        }

    }

    // 1. Storage für die Zusatzdaten definieren
    public static class AttachedProperty
    {
        private static readonly ConditionalWeakTable<object, Dictionary<string, object?>> _storage = new();

        public static void SetAttachedProperty(this IDTO target, string propertyName, object? value)
        {
            var properties = _storage.GetOrCreateValue(target);
            properties[propertyName] = value;
        }

        public static T? GetAttachedProperty<T>(this IDTO target, string propertyName)
        {
            if (_storage.TryGetValue(target, out var properties) &&
                properties.TryGetValue(propertyName, out var value) &&
                value is T typedValue)
            {
                return typedValue;
            }
            return default;
        }
    }
}

//// 2. Verwendung mit DTO und SQL-Join-Daten
//var dto = new UserDto { Id = 1, Name = "Max Mustermann" };

//// Wert aus SQL-Join anheften
//dto.SetAttachedProperty("JoinedRoleName", "Administrator");

//// Wert abrufen
//string? role = dto.GetAttachedProperty<string>("JoinedRoleName");

