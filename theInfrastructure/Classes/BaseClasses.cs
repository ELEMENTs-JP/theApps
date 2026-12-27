using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using System.Reflection.Metadata;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace theInfrastructure
{

    public class PropertyFilter
    {
        public string Property { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }

    public class DTO : IDTO
    {
        public Guid GUID { get; set; } = Guid.Empty;
        public Guid MasterGUID { get; set; } = Guid.Empty;
        public string? ID { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Content { get; set; } = string.Empty;
        public string ItemType { get; set; } = string.Empty;
        public string? Matchcode { get; set; } = string.Empty;
        // not mapped 
        public string? RelationType { get; set; } = string.Empty;
        // Metadata 
        public Metadata Metadata { get; set; } = new();

        // Properties 
        public List<ItemProperty> Properties { get; set; } = new List<ItemProperty>();

        [NotMapped]
        public string this[string propertyName]
        {
            get
            {
                string searchPattern = propertyName ?? string.Empty;

                // TODO: INFO: Equals anstatt Contains bzgl. exakter Suche 
                ItemProperty prop = Properties.Find(p => p?.Property != null && p.Property.Equals(searchPattern, StringComparison.OrdinalIgnoreCase)) ?? ItemProperty.Empty(searchPattern);
                return prop.Value;
            }
            set
            {
                // Wert setzen 
                var existing = Properties.Find(p => p.Property.Equals(propertyName, StringComparison.OrdinalIgnoreCase));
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

        public void SetContent(string content, IAppService app)
        { }
        public string GetContent(IAppService app)
        {
            return string.Empty;
        }
        public string Description()
        {
            string description = this["Description"].ToSecureString();
            if (string.IsNullOrEmpty(description))
            {
                description = this["Content"].ToSecureString();
            }
            if (string.IsNullOrEmpty(description))
            {
                description = this.Content.ToSecureString();
            }
            return description;
        }

        public async Task<List<IDTO>> GetRelatedItems(ISqlDatabaseService sql,
              string ItemType, AssociationTyp typ = AssociationTyp.Children)
        {
            return new List<IDTO>();
        }
        public async Task<List<IDTO>> GetChildren(ISqlDatabaseService sql, string ItemType)
        {
            return new List<IDTO>();
        }
        public async Task<List<IDTO>> GetParents(ISqlDatabaseService sql, string ItemType)
        {
            return new List<IDTO>();
        }
        public void Assign(ISqlDatabaseService sql,
                IDTO dtoToAssign, AssociationTyp typ = AssociationTyp.Children)
        {
            
        }
        public async Task Remove(ISqlDatabaseService sql,
            IDTO dtoToRemove)
        {
            
        }

        public async Task Save(ISqlDatabaseService sql)
        { }

        public DateTime ToStartDate()
        {
            if (DateTime.TryParse(this["Start"], CultureInfo.GetCultureInfo("de-DE"), DateTimeStyles.None, out DateTime d))
                return d;

            if (DateTime.TryParse(this["StartDatum"], CultureInfo.GetCultureInfo("de-DE"), DateTimeStyles.None, out d))
                return d;

            if (DateTime.TryParse(this["Datum"], CultureInfo.GetCultureInfo("de-DE"), DateTimeStyles.None, out d))
                return d;

            return this.Metadata.CreatedAt;
        }

        public DateTime ToEndeDate()
        {
            if (DateTime.TryParse(this["Ende"], CultureInfo.GetCultureInfo("de-DE"), DateTimeStyles.None, out DateTime d))
                return d;

            if (DateTime.TryParse(this["EndeDatum"], CultureInfo.GetCultureInfo("de-DE"), DateTimeStyles.None, out d))
                return d;

            if (DateTime.TryParse(this["End"], CultureInfo.GetCultureInfo("de-DE"), DateTimeStyles.None, out d))
                return d;

            if (DateTime.TryParse(this["Zieldatum"], CultureInfo.GetCultureInfo("de-DE"), DateTimeStyles.None, out d))
                return d;

            if (DateTime.TryParse(this["Datum"], CultureInfo.GetCultureInfo("de-DE"), DateTimeStyles.None, out d))
                return d;

            return DateTime.Now.Date;
        }

    }
}
