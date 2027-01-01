using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Hosting;
using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using theInfrastructure;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace theInfrastructure
{
    public class BaseBoardCtl : ComponentBase, IAsyncDisposable
    {
        [Inject] public IJSRuntime JS { get; set; } = default!;
        [Inject] public ISecurityService sec { get; set; } = default!;
        [Inject] public IMessagingBusService msg { get; set; } = default!;
        [Inject] public IAppService appService { get; set; } = default!;
        [Inject] public ISqlDatabaseService sql { get; set; } = default!;

        [Parameter]
        public IDTO Item { get; set; } // Board Konfiguration 

        [Parameter]
        public BoardMode Mode { get; set; } = BoardMode.all;

        [Parameter]
        public IDTO RelatedItem { get; set; } // Related

        [Parameter]
        public PropertyFilter Filter { get; set; } = new(); // Board Property 

        public List<IDTO> Items { get; set; } = new();

        public string ZoneParameter { get; set; } = string.Empty;
        public string SortParameter { get; set; } = string.Empty;

        public async Task Init()
        {
            // Related Search
            if (Mode == BoardMode.byRelated && RelatedItem != null)
            {
                await LoadByRelated();
            }

            // Query Full Search
            if (Mode == BoardMode.all)
            {
                await LoadAllItems();
            }
        }
        public async Task LoadByRelated()
        {
            // Items 
            Items.Clear();

            // Item
            if (Item == null)
                return;

            // ItemType 
            string ItemType = Item["ItemType"].ToSecureString();
            if (string.IsNullOrEmpty(ItemType))
                return;

            // Related Search
            if (Mode == BoardMode.byRelated && RelatedItem != null)
            {
                Items = await RelatedItem.GetRelatedItems(sql, ItemType, AssociationTyp.NULL);
            }

            // Filter 
            if (Filter != null &&
                    !string.IsNullOrEmpty(Filter?.Property) &&
                    !string.IsNullOrEmpty(Filter?.Value))
            {
                // Filter 

                Items = Items.Where(se => se[Filter.Property].ToSecureString() == Filter.Value.ToSecureString()).ToList();
            }
        }
        public async Task LoadAllItems()
        {
            // Items 
            Items.Clear();

            // Item
            if (Item == null)
                return;

            // ItemType 
            string ItemType = Item["ItemType"].ToSecureString();
            if (string.IsNullOrEmpty(ItemType))
                return;

            // Query Full Search
            if (Mode == BoardMode.all)
            {
                IQueryParameter qp = QueryParameter.Default(".");
                qp.MasterGUID = sql.MasterGUID;
                qp.ItemType = ItemType;

                // Run
                IQueryResult result = await sql.GetItems(qp);
                Items = result.Items;
            }

            // Filter 
            if (Filter != null && 
                    !string.IsNullOrEmpty(Filter?.Property) && 
                    !string.IsNullOrEmpty(Filter?.Value))
            {
                // Filter 

                Items = Items.Where(se => se[Filter.Property].ToSecureString() == Filter.Value.ToSecureString()).ToList();
            }
        }

        public async Task<IDTO> UpdateMetadata(string value, IDTO entry, string column = "Typ")
        {
            if (entry == null)
                return null;

            entry[column] = value;
            await sql.Update(entry);

            await InvokeAsync(StateHasChanged);

            return entry;
        }
        public async Task ToArchive(IDTO item)
        {
            if (item != null)
            {
                item["OriginalItemType"] = item.ItemType;
                await sql.ChangeItemType(item, "Archive");

                msg.Publish("Info", BusAction.Info, "Eintrag ins Archiv verschoben.");
            }
        }
        public async ValueTask DisposeAsync()
        {
            try
            {
                

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("FAIL : DISPOSE : BoardComp : " + ex.Message);
            }
        }
    }
    public class BaseCtl : ComponentBase, IAsyncDisposable
    {
        [Inject]
        public IMessagingBusService msg { get; set; } = default!;

        [Inject]
        public ISqlDatabaseService sql { get; set; } = default!;

        [Inject]
        public ISecurityService sec { get; set; } = default!;

        [Inject]
        public ILocalizationService loc { get; set; } = default!;

        [Inject]
        public ISearchService searchService { get; set; } = default!;

        [Inject]
        public IAppService appService { get; set; } = default!;

        [Inject]
        public IJSRuntime JS { get; set; } = default!;

        [Inject]
        public NavigationManager nm { get; set; } = default!;

        [Inject]
        public IWebHostEnvironment env { get; set; } = default!;

        [Inject]
        public INotificationService notify { get; set; } = default!;

        [Parameter]
        public BoxStyle BoxStyle { get; set; } = BoxStyle.Edit;

        // Events 
        protected override async Task OnInitializedAsync()
        {
            msg.OnMessage += OnMessageIncome;
        }

        // Callback 
        private async void OnMessageIncome(AppMessage message)
        {
            if (message.Action == BusAction.Refresh)
            {
               
            }
        }

        public async Task OpenInNewTab(string targetUrl)
        {
            await JS.InvokeVoidAsync("open", targetUrl, "_blank");
        }

        public string GetBoxStyle()
        {
            if (this.BoxStyle == BoxStyle.Edit)
            {
                return " editbox ";
            }
            else if (this.BoxStyle == BoxStyle.Add)
            {
                return " addbox ";
            }
            else if (this.BoxStyle == BoxStyle.Search)
            {
                return " searchbox ";
            }
            else
            {
                return " ";
            }
        }

        public async ValueTask DisposeAsync()
        {
            try
            {
                msg.OnMessage -= OnMessageIncome;

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("FAIL : DISPOSE : BoardComp : " + ex.Message);
            }
        }
    }
}