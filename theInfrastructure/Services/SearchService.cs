using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace theInfrastructure
{
    public class SearchService : ISearchService, INotifyPropertyChanged, IDisposable
    {
        // Fields 
        IWebHostEnvironment Environment;
        ISqlDatabaseService SqlService;

        public List<IDTO> Store { get; set; } = new();

        // CTR 
        public SearchService()
        {
            Init();

            this.PropertyChanged += AppService_PropertyChanged;
        }
        public SearchService(IWebHostEnvironment env, ISqlDatabaseService sql)
        {
            Environment = env;
            SqlService = sql;

            Init();

            this.PropertyChanged += AppService_PropertyChanged;
        }

        public async Task Init()
        {
            Store.Clear();
            
            // Individuall Apps 
            IQueryParameter qp = new QueryParameter();
            qp.MasterGUID = SqlService.MasterGUID;
 

            IQueryResult result = await SqlService.Search(qp);
            Store = result.Items;

            Store.RemoveByItemTypesByStrings(new[] { "Comment", "Employee", "Principal", "User", "Permission", "FinanceRelevantFile", "ConfidencialFile" });
        }

        public async Task<List<IDTO>> Search(string matchcode)
        {
            string searchInput = matchcode?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(searchInput))
            {
                return new List<IDTO>();
            }

            // Suchbegriffe am Leerzeichen aufsplitten und leere Einträge entfernen
            string[] searchTerms = searchInput.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            return Store.Where(se =>
                !string.IsNullOrEmpty(se.Matchcode) &&
                (
                    searchTerms.Any(term => se.Matchcode.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    se.Matchcode.MatchesPropertySearch(searchInput)
                )
            )
            .OrderBy(se =>
                // 1. & 2. Vorschlag: Prüft, ob der Matchcode mit mindestens einem Begriff startet
                searchTerms.Any(term => se.Matchcode.StartsWith(term, StringComparison.OrdinalIgnoreCase)) ? 0 : 1
            )
            .ThenBy(se =>
                // 3. Vorschlag: Kleinsten Treffer-Index aller Begriffe ermitteln
                searchTerms
                    .Select(term => se.Matchcode.IndexOf(term, StringComparison.OrdinalIgnoreCase))
                    .Where(idx => idx >= 0)
                    .DefaultIfEmpty(int.MaxValue)
                    .Min()
            )
            .ThenBy(se =>
                // 4. Vorschlag: String-Länge (kürzere Matchcodes sind relevanter/exakter)
                se.Matchcode.Length
            )
            .ThenBy(se =>
                // Reiner Alphabetischer Fallback
                se.Matchcode
            )
            .ToList();
        }
    
        public int CountByItemType(string itemtype)
        {
            int count = Store.Where(se => se.ItemType.ToLowerInvariant() == itemtype.ToLowerInvariant()).Count();
            return count;
        }
        public List<string> ValuesByColumn(string itemType, string column)
        {
            return Store
                .Where(se => se.ItemType == itemType)
                .Select(se => se[column])
                    .Where(val => !string.IsNullOrWhiteSpace(val))
                    .Distinct()
                    .Order()
                        .ToList();
        }
        
        // Property Changed 
        private void AppService_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "App")
            { 
            
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            try
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            }
            catch (Exception ex)
            {
                Debug.WriteLine("FAIL: Property Changed: " + ex.Message);
            }
        }

        // Dispose
        public void Dispose()
        {
            try
            {
                this.PropertyChanged -= AppService_PropertyChanged;
                GC.Collect();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("FAIL: Property Changed: " + ex.Message);
            }

        }
    }
}