using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_PESTEL : BaseItemType, IItemType
    {
        public ItemType_PESTEL()
        {
            Name = "PESTEL";
            Title = "PESTEL";
            this.InSubNavigation = true;
            this.Order = 23;
            Description = "";
            this.IsPathElement = false;
            this.AppItemType = false;
            this.HtmlIcon = "";

            // Related ItemTypes for Search 
            RelatedItemTypes = new() { new() { ItemType = "Strategy" }, new() { ItemType = "Initiative" } };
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
                    Column = "Scope",
                    Title = "Allgemeiner Scope",
                    Typ = FieldTyp.Markdown,
                    CSS = "col-12 col-xl-7",
                    Description = "Der allg. Scope der PESTEL Analyse",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });
                fields.Add(new Field()
                {
                    Column = "Factors",
                    Title = "Faktoren",
                    Typ = FieldTyp.ListBox,
                    CSS = "col-12 col-lg-5",
                    Description = "Welche Faktoren dekt die PESTEL Analyse ab.",
                    OnDisplay = new FieldDisplay(true, false, false, false),
                });





                fields.Add(new Field()
                {
                    Column = "-anls-",
                    Title = "Analysis",
                    Typ = FieldTyp.HR,
                    CSS = "col-12"
                });
                fields.Add(new Field()
                {
                    Column = "Assess",
                    Title = "Assess",
                    Typ = FieldTyp.Markdown,
                    CSS = "col-12 col-lg-6",
                    Description = "",
                    OnDisplay = new FieldDisplay(true, false, false, false),
                });

                fields.Add(new Field()
                {
                    Column = "Implications",
                    Title = "Implications",
                    Typ = FieldTyp.Markdown,
                    CSS = "col-12 col-lg-6",
                    Description = "",
                    OnDisplay = new FieldDisplay(true, false, false, false),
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
                    Column = "PESTEL",
                    Title = "PESTEL",
                    Typ = FieldTyp.TextBlock,
                    CSS = "col-12 col-lg-4",
                    Description = "",
                    OnDisplay = new FieldDisplay(true, false, true, false),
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
