using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using theInfrastructure;
using static GeminiService;

namespace theDatabase
{
    public partial class tbl_CON_Content : IDTO, ISE, IMetadata
    {
        // Fields 
        #region Properties
        // Identify 
        [Key]
        [Required]
        public Guid GUID { get; set; }

        [Required]
        public Guid MasterGUID { get; set; }
        
        // Identify 
        public string? ID { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string ItemType { get; set; } = string.Empty;

        // Title // Content // Matchcode 
        [MaxLength(500)]
        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Content { get; set; } = string.Empty;

        [MaxLength(4000)]
        public string? Matchcode { get; set; } = string.Empty;
        #endregion

        // Metadata 
        public Metadata Metadata { get; set; } = new();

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

        [NotMapped]
        public string? RelationType { get; set; } = string.Empty; // IRelationDTO 

        public void SetContent(string content, IAppService app)
        {
            IItemType? it = app.BuildItemType(this.ItemType).Result;
            if (it != null)
            {
                IField? field = it.GetFields().Result.Find(se => se.IsDescription == true);
                if (field != null)
                {
                    this[field.Column] = content;
                }
            }

        }
        public string GetContent(IAppService app)
        {
            IItemType? it = app.BuildItemType(this.ItemType).Result;
            if (it != null)
            {
                IField? field = it.GetFields().Result.Find(se => se.IsDescription == true);
                if (field != null)
                {
                    string content = this[field.Column];
                    return content;
                }
            }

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
                description = this["Beschreibung"].ToSecureString();
            }
            if (string.IsNullOrEmpty(description))
            {
                description = this.Content.ToSecureString();
            }
            if (string.IsNullOrEmpty(description))
            {
                description = this["Note"].ToSecureString();
            }
            if (string.IsNullOrEmpty(description))
            {
                description = this["Ergebnis"].ToSecureString();
            }
            if (string.IsNullOrEmpty(description))
            {
                description = this["Information"].ToSecureString();
            }
            if (string.IsNullOrEmpty(description))
            {
                description = this["Result"].ToSecureString();
            }
            if (string.IsNullOrEmpty(description))
            {
                description = this["Value"].ToSecureString();
            }
            //if (string.IsNullOrEmpty(description))
            //{
            //    description = this["In-Scope"].ToSecureString();
            //}
            //if (string.IsNullOrEmpty(description))
            //{
            //    description = this["Out-of-Scope"].ToSecureString();
            //}
            if (string.IsNullOrEmpty(description))
            {
                description = this.Content.ToSecureString();
            }

        

            return description;
        }

        public DateTime ToStartDate()
        {
            if (DateTime.TryParse(this["Start"], CultureInfo.GetCultureInfo("de-DE"), DateTimeStyles.None, out DateTime d))
                return d;
            
            if (DateTime.TryParse(this["StartDatum"], CultureInfo.GetCultureInfo("de-DE"), DateTimeStyles.None, out d))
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
            
            if (DateTime.TryParse(this["Datum"], CultureInfo.GetCultureInfo("de-DE"), DateTimeStyles.None, out d))
                return d;

            if (DateTime.TryParse(this["Date"], CultureInfo.GetCultureInfo("de-DE"), DateTimeStyles.None, out d))
                return d;

            return DateTime.Now.Date;
        }

        // Helper 
        public async Task<List<IDTO>> GetRelatedItems(ISqlDatabaseService sql, 
                string ItemType, AssociationTyp typ = AssociationTyp.Children)
        {
            IDTO parent = this as IDTO;
            IQueryResult result = await sql.GetRelatedItems(parent, ItemType, typ);
            return result.Items;
        }
        public void Assign(ISqlDatabaseService sql, 
                IDTO dtoToAssign, AssociationTyp typ = AssociationTyp.Children)
        {
            IDTO parent = this as IDTO;

            sql.Assign(parent, dtoToAssign, typ);
        }
        public async Task Remove(ISqlDatabaseService sql, 
            IDTO dtoToRemove)
        {
            IDTO parent = this as IDTO;
            await sql.Remove(parent, dtoToRemove);
        }

        public async Task<List<IDTO>> GetChildren(ISqlDatabaseService sql, string ItemType)
        {
            IDTO related = this as IDTO;
            return await sql.GetChildren(related, ItemType);
        }
        public async Task<List<IDTO>> GetParents(ISqlDatabaseService sql, string ItemType)
        {
            IDTO related = this as IDTO;
            return await sql.GetParents(related, ItemType);
        }


        public async Task Save(ISqlDatabaseService sql)
        {
            IDTO item = this as IDTO;
            await sql.Update(item);
        }

    }
}
