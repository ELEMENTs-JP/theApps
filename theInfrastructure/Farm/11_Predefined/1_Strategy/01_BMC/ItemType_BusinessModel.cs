using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_BusinessModel : BaseItemType, IItemType
    {
        public ItemType_BusinessModel()
        {
            Name = "BusinessModel";
            Title = "Business Model";
            this.InSubNavigation = false;
            this.Order = 1;
            Description = "";
            this.IsPathElement = true;
            this.AppItemType = true;
            this.HtmlIcon = "";

            // Related ItemTypes for Search 
            RelatedItemTypes = new() { new() { ItemType = "Element" } };

            // KI Config 
            this.KiConfiguration.ListConfig.IsListGeneratorActive = true;
            this.KiConfiguration.ListConfig.Title = "Geschäftsmodelle erstellen";
            this.KiConfiguration.ListConfig.Kontext = "Das Unternehmen wird in Deutschland gegründet";
            this.KiConfiguration.ListConfig.Role = "IHK Berater, Unternehmensberater";
            this.KiConfiguration.ListConfig.Aufgabe = "Erstelle eine flache Liste vielfältiger, eigenständiger Geschäftsmodelle auf Deutsch";
            this.KiConfiguration.OptimizerConfig.IsItemOptimizerActive = true;
            this.KiConfiguration.DeveloperConfig.IsItemDeveloperActive = true;
        }

        // Views 
        public override async Task<List<IEditView>> GetViews(string typ = "")
        {
            List<IEditView> Views = new();

            //Views.Add(new EditView()
            //{
            //    Name = "Definition",
            //    Title = "Definition",
            //    Description = "Die Produktdefinition",
            //});

            return Views;
        }

        public override async Task<List<IField>> GetFields(string view = "")
        {
            // Fields 
            List<IField> fields = new List<IField>();

            //if(view == "Definition" )
            //{
            //    fields.Add(new Field()
            //    {
            //        Column = "Inhalt",
            //        Title = "Inhalt",
            //        Typ = FieldTyp.ContentBox,
            //        CSS = "col-12",
            //        Description = "Die Definition des Produktes",
            //        OnDisplay = new FieldDisplay(true, true, false, false),
            //    });
            //}

            if (view == "" || view == "init")
            {
                fields.Add(new Field()
                {
                    Column = "Value",
                    Title = "Nutzen",
                    Typ = FieldTyp.Markdown,
                    CSS = "col-12 col-xl-12",
                    Description = "Der Nutzen des Produktes",
                    IsDescription = true,
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });
                fields.Add(new Field()
                {
                    Column = "USP",
                    Title = "USP",
                    Typ = FieldTyp.Markdown,
                    CSS = "col-12 col-xl-12",
                    Description = "Das Einzigartigkeitsargument",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });

                fields.Add(new Field()
                {
                    Column = "-s-",
                    Title = "Scope",
                    Typ = FieldTyp.HR,
                    CSS = "col-12"
                });
                fields.Add(new Field()
                {
                    Column = "In-Scope",
                    Title = "In-Scope",
                    Typ = FieldTyp.ListBox,
                    CSS = "col-12 col-lg-6",
                    Description = "Was ist abgedeckt.",
                    OnDisplay = new FieldDisplay(true, false, false, false),
                    LabelCSS = "text-success",
                });

                fields.Add(new Field()
                {
                    Column = "Out-of-Scope",
                    Title = "Out-of-Scope",
                    Typ = FieldTyp.ListBox,
                    CSS = "col-12 col-lg-6",
                    Description = "Was ist nicht abgedeckt.",
                    OnDisplay = new FieldDisplay(true, false, false, false),
                    LabelCSS = "text-danger",
                });

                fields.Add(new Field()
                {
                    Column = "-z-",
                    Title = "Zuordnung",
                    Typ = FieldTyp.HR,
                    CSS = "col-12"
                });

                fields.Add(new Field()
                {
                    Column = "Datum",
                    Title = "Veröffentlichung",
                    Typ = FieldTyp.Date,
                    CSS = "col-12 col-lg-4",
                    Description = "Wann wurd, wurde das Produkt veröffentlicht?",
                });

                fields.Add(new Field()
                {
                    Column = "Owner",
                    Title = "Owner",
                    Typ = FieldTyp.Select,
                    ItemType = "User",
                    CSS = "col-12 col-lg-4",
                    Description = "Wer ist der Owner dieses Produktes?",
                });

                fields.Add(new Field()
                {
                    Column = "Typ",
                    Title = "Typ",
                    Typ = FieldTyp.DropDown,
                    CSS = "col-12 col-lg-4",
                    Description = "Typ des Produktes?",
                    DefaultValue = "Cloud",
                    Items = new List<string>() { "Cloud", "Local", "Service" },
                });

                fields.Add(new Field()
                {
                    Column = "Canvas",
                    Title = "Canvas",
                    Typ = FieldTyp.DropDown,
                    CSS = "col-12 col-lg-4",
                    Description = "Canvas",
                    DefaultValue = "normal",
                    Items = new List<string>() { "normal", "erweitert" },
                });
            }
            


            return fields;
        }

        public override async Task<List<ComponentDefinition>> GetMainComponents(string typ = "", IDTO item = null)
        {
            List<ComponentDefinition> comps = new List<ComponentDefinition>();

            comps.Add(new ComponentDefinition
            {
                Namespace = "theControls",
                ClassName = "BmcComp",
                Name = "Business Model Canvas",
                CSS = " col-12 my-3 border rounded-2 p-2 bg-surface ",
                Group = "OKR",
                Parameters = new Dictionary<string, object> 
                { { "Item", Helper.GetBoardConfigItem("BMC") }, { "RelatedItem", item }, { "Mode", BoardMode.byRelated } }
            });

            return comps;
        }

        public override async Task<IDTO> OnCreateItem(IItemEventArgs args)
        {
            await base.OnCreateItem(args);

            // RETURN 
            return args.Item;
        }
        public override async Task<IDTO> AfterCreateItem(IItemEventArgs args)
        {
            await base.AfterCreateItem(args);

            // return 
            return args.Item;
        }

    }
}
