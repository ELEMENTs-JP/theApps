using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_Wettbewerber : BaseItemType, IItemType
    {
        public ItemType_Wettbewerber()
        {
            Name = "Wettbewerber";
            Title = "Wettbewerber";
            this.InSubNavigation = false;
            this.Order = 31;
            Description = "";
            this.IsPathElement = false;
            this.AppItemType = false;
            this.HtmlIcon = "";
            this.Line = true;

            // Related ItemTypes for Search 
            // RelatedItemTypes = new() { new() { ItemType = "Brand" }, new() { ItemType = "Campagin" } };

            // Ki Konfiguration
            this.KiConfiguration = Helper.GetKiConfig(this.Name);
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

            if (view == "" || view == "init")
            {
                fields.Add(new Field()
                {
                    Column = "Inhalt",
                    Title = "Beschreibung",
                    Typ = FieldTyp.Markdown,
                    IsDescription = true,
                    CSS = "col-12 col-xl-12",
                    Description = "Beschreibung",
                    OnDisplay = new() { Add = true, Edit = true, Table = false, Related = false },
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
                    Description = "Veröffentlichung",
                });

                fields.Add(new Field()
                {
                    Column = "Owner",
                    Title = "Owner",
                    Typ = FieldTyp.Select,
                    ItemType = "User",
                    CSS = "col-12 col-lg-4",
                    Description = "Wer ist der Owner",
                });

                fields.Add(new Field()
                {
                    Column = "Typ",
                    Title = "Typ",
                    Typ = FieldTyp.Text,
                    CSS = "col-12 col-lg-4",
                    Description = "Typ der Zielgruppe",
                    DefaultValue = "B2C",
                    Items = new List<string>() { "B2C", "B2B", 
                        "Kalt", "Warm", "Heiß", 
                        "Endnutzer", "Entscheider", "Beeinflusser",
                        "Primär", "Sekundär", "Ausschluss",
                        "Massenmarkt", "Nische", "Lokal" },
                });
            }
            


            return fields;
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
