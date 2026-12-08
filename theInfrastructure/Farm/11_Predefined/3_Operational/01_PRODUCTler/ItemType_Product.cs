using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_Product : BaseItemType, IItemType
    {

        public ItemType_Product()
        {
            Name = "Product";
            Title = "Product";
            this.InSubNavigation = false;
            this.Order = 1;
            Description = "";
            this.IsPathElement = true;
            this.AppItemType = true;
            this.HtmlIcon = "";

            // Related ItemTypes for Search 
            RelatedItemTypes = new() { new() { ItemType = "Feature" }, new() { ItemType = "Epic" } };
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
                CSS = "col-12",
                Description = "Wie sieht der Nutzen dieses Produktes aus?",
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
                Typ = FieldTyp.TextArea,
                CSS = "col-12 col-lg-6",
                Description = "Was ist abgedeckt.",
                OnDisplay = new FieldDisplay(true, false, false, false),
                LabelCSS = "text-success",
            });

            fields.Add(new Field()
            {
                Column = "Out-of-Scope",
                Title = "Out-of-Scope",
                Typ = FieldTyp.TextArea,
                CSS = "col-12 col-lg-6",
                Description = "Was ist nicht abgedeckt.",
                OnDisplay = new FieldDisplay(true, false, false, false),
                LabelCSS = "text-danger",
            });

            //fields.Add(new Field()
            //{
            //    Column = "-t-",
            //    Title = "Metadaten",
            //    Typ = FieldTyp.HR,
            //    CSS = "col-12"
            //});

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
                Column = "-",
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
