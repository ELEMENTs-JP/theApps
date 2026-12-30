using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public enum GeoLevel { Land, Region, Stadt }
    public class ItemType_GeoInformation : BaseItemType, IItemType
    {
        private GeoLevel level = default;
        public ItemType_GeoInformation(GeoLevel Level)
        {
            Name = Level.ToString();
            Title = Level.ToString();
            this.InSubNavigation = false;
            this.Order = 21;
 
            this.IsPathElement = false;
            this.AppItemType = false;
            this.HtmlIcon = "";

            // Related ItemTypes for Search 
            //RelatedItemTypes = new() { new() { ItemType = "Feature" }, new() { ItemType = "Epic" } };

            if (Level == GeoLevel.Land)
            {
                this.Order = 21;
                this.InSubNavigation = false;
                this.Line = true;
                Description = "";
                RelatedItemTypes = new() { new() { ItemType = "Region" } };

                this.KiConfiguration = Helper.GetKiConfig(this.Name);
            }
            else if (Level == GeoLevel.Region)
            {
                this.Order = 22;
                this.InSubNavigation = true;
                Description = "";
                RelatedItemTypes = new() { new() { ItemType = "Land" }, new() { ItemType = "Stadt" } };

                this.KiConfiguration = Helper.GetKiConfig(this.Name);
            }
            else if (Level == GeoLevel.Stadt)
            {
                this.Order = 23;
                this.InSubNavigation = true;
                Description = "";
                RelatedItemTypes = new() { new() { ItemType = "Region" } };
            }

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
                    Column = "Beschreibung",
                    Title = "Beschreibung",
                    Typ = FieldTyp.Markdown,
                    CSS = "col-12 col-xl-12",
                    IsDescription = true,
                    Description = "Beschreibt die Einzigartigkeit",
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
