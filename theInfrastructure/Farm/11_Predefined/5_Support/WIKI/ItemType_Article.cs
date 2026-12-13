using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_Article : BaseItemType, IItemType
    {

        public ItemType_Article()
        {
            Name = "Article";
            Title = "Article";
            this.InSubNavigation = true;
            this.Order = 2;
            Description = "";
            this.IsPathElement = false;
            this.AppItemType = false;
            this.HtmlIcon = "";

            // Related ItemTypes for Search 
            RelatedItemTypes = new() { new() { ItemType = "Handbook" }, new() { ItemType = "Text" } };
        }

        // Views 
        public virtual async Task<List<IEditView>> GetViews(string typ = "")
        {
            List<IEditView> Views = new();

            Views.Add(new EditView()
            {
                Name = "Editor",
                Title = "Editor",
                Description = "Editor",
            });

            return Views;
        }

        public override async Task<List<IField>> GetFields(string view = "")
        {
            // Fields 
            List<IField> fields = new List<IField>();

            if (view == "Editor")
            {
                fields.Add(new Field()
                {
                    Column = "Editor",
                    Title = "Editor",
                    Typ = FieldTyp.ContentBox,
                    CSS = "col-12",
                    Description = "",
                    OnDisplay = new FieldDisplay(true, false, false, false),
                });
            }

            if (view == "" || view == "init")
            {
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
                    Description = "Wann war die Veröffentlichung?",
                });

                fields.Add(new Field()
                {
                    Column = "-",
                    Title = "Owner",
                    Typ = FieldTyp.Select,
                    ItemType = "User",
                    CSS = "col-12 col-lg-4",
                    Description = "Wer ist der Owner?",
                });

                fields.Add(new Field()
                {
                    Column = "Typ",
                    Title = "Typ",
                    Typ = FieldTyp.DropDown,
                    CSS = "col-12 col-lg-4",
                    Description = "Typ",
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
