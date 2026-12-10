using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_ProductOutput : BaseItemType, IItemType
    {
        public enum ProductOutputTyp { Release, Version, Edition }

        public ProductOutputTyp Typ { get; set; }
        public ItemType_ProductOutput(ProductOutputTyp typ)
        {
            Name = typ.ToString();
            Title = typ.ToString();
            Typ = typ;

            Description = "";
            this.HtmlIcon = "";


            if (Typ == ProductOutputTyp.Version)
            {
                this.InSubNavigation = false;
                this.Order = 21;
                this.Line = true;

                // Related ItemTypes for Search 
                RelatedItemTypes = new() { new() { ItemType = "Product" }, new() { ItemType = "Feature" }, 
                    new() { ItemType = "Edition" }, new() { ItemType = "Release" } };
            }
            if (Typ == ProductOutputTyp.Edition)
            {
                this.InSubNavigation = true;
                this.Order = 22;

                // Related ItemTypes for Search 
                RelatedItemTypes = new() { new() { ItemType = "Version" }};
            }
            if (Typ == ProductOutputTyp.Release)
            {
                this.InSubNavigation = true;
                this.Order = 23;

                // Related ItemTypes for Search 
                RelatedItemTypes = new() { new() { ItemType = "Edition" }, new() { ItemType = "Version" } };
            }

       
        }

        // Views 
        public virtual async Task<List<IEditView>> GetViews(string typ = "")
        {
            List<IEditView> Views = new();



            return Views;
        }

        public override async Task<List<IField>> GetFields(string view = "")
        {
            // Fields 
            List<IField> fields = new List<IField>();

            fields.Add(new Field()
            {
                Column = "Value",
                Title = "Nutzen",
                Typ = FieldTyp.TextArea,
                CSS = "col-12 col-xl-6",
                Description = "Wie sieht der Nutzen dieses Produktes aus?",
                OnDisplay = new FieldDisplay(true, true, false, false),
            });

            fields.Add(new Field()
            {
                Column = "Changelog",
                Title = "Changelog",
                Typ = FieldTyp.TextArea,
                CSS = "col-12 col-xl-6",
                Description = "Welche Änderungen sind enthalten?",
                OnDisplay = new FieldDisplay(true, true, false, false),
            });

            if (this.Typ == ProductOutputTyp.Release)
            {
                fields.Add(new Field()
                {
                    Column = "Major",
                    Title = "Major",
                    Typ = FieldTyp.Text,
                    CSS = "col-12 col-xl-3",
                    Description = "Versionsnummer",
                    OnDisplay = new FieldDisplay(true, true, true, false),
                });
                fields.Add(new Field()
                {
                    Column = "Minor",
                    Title = "Minor",
                    Typ = FieldTyp.Text,
                    CSS = "col-12 col-xl-3",
                    Description = "Releasenummer",
                    OnDisplay = new FieldDisplay(true, true, true, false),
                });
                fields.Add(new Field()
                {
                    Column = "Update",
                    Title = "Update",
                    Typ = FieldTyp.Text,
                    CSS = "col-12 col-xl-3",
                    Description = "Nr. des Updates",
                    OnDisplay = new FieldDisplay(true, true, true, false),
                });
                fields.Add(new Field()
                {
                    Column = "Fix",
                    Title = "Fix",
                    Typ = FieldTyp.Text,
                    CSS = "col-12 col-xl-3",
                    Description = "Nr. des Fix",
                    OnDisplay = new FieldDisplay(true, true, true, false),
                });
            }

            if (this.Typ == ProductOutputTyp.Release ||
                this.Typ == ProductOutputTyp.Version)
            {
                fields.Add(new Field()
                {
                    Column = "Datum",
                    Title = "Datum",
                    Typ = FieldTyp.Date,
                    CSS = "col-12 col-xl-12",
                    Description = "Welche Änderungen sind enthalten?",
                    OnDisplay = new FieldDisplay(true, true, true, true),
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
