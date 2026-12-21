using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_KPI : BaseItemType, IItemType
    {
        public ItemType_KPI()
        {
            Name = "KPI";
            Title = "Business Scorecard KPI";
            this.InSubNavigation = true;
            this.Order = 21;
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
                    Column = "Beschreibung",
                    Title = "Strategisches Ziel",
                    Typ = FieldTyp.Markdown,
                    CSS = "col-12 col-xl-12",
                    Description = "Beschreibung des strategischen Ziels",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });

                fields.Add(new Field()
                {
                    Column = "-ino-",
                    Title = "Kennzahl und Messung",
                    Typ = FieldTyp.HR,
                    CSS = "col-12"
                });
                fields.Add(new Field()
                {
                    Column = "KPI",
                    Title = "KPI",
                    Typ = FieldTyp.Text,
                    CSS = "col-12 col-lg-6",
                    Description = "",
                    OnDisplay = new FieldDisplay(true, false, false, false),
                });
                fields.Add(new Field()
                {
                    Column = "Target",
                    Title = "Target",
                    Typ = FieldTyp.Text,
                    CSS = "col-12 col-lg-6",
                    Description = "",
                    OnDisplay = new FieldDisplay(true, false, false, false),
                });
                //fields.Add(new Field()
                //{
                //    Column = "Einheit",
                //    Title = "Einheit",
                //    Typ = FieldTyp.Text,
                //    CSS = "col-12 col-lg-4",
                //    Description = "",
                //    OnDisplay = new FieldDisplay(true, false, false, false),
                //});
                //fields.Add(new Field()
                //{
                //    Column = "Berechnungslogik",
                //    Title = "Berechnungslogik",
                //    Typ = FieldTyp.Text,
                //    CSS = "col-12 col-lg-4",
                //    Description = "",
                //    OnDisplay = new FieldDisplay(true, false, false, false),
                //});
                //fields.Add(new Field()
                //{
                //    Column = "Datenquelle",
                //    Title = "Datenquelle",
                //    Typ = FieldTyp.Text,
                //    CSS = "col-12 col-lg-4",
                //    Description = "",
                //    OnDisplay = new FieldDisplay(true, false, false, false),
                //});
                //fields.Add(new Field()
                //{
                //    Column = "Messintervall",
                //    Title = "Messintervall",
                //    Typ = FieldTyp.Text,
                //    CSS = "col-12 col-lg-4",
                //    Description = "",
                //    OnDisplay = new FieldDisplay(true, false, false, false),
                //});
                //fields.Add(new Field()
                //{
                //    Column = "Wirkrichtung",
                //    Title = "Wirkrichtung",
                //    Typ = FieldTyp.Text,
                //    CSS = "col-12 col-lg-4",
                //    Description = "",
                //    OnDisplay = new FieldDisplay(true, false, false, false),
                //});


                //fields.Add(new Field()
                //{
                //    Column = "-znv-",
                //    Title = "Zielwerte und Bewertung",
                //    Typ = FieldTyp.HR,
                //    CSS = "col-12"
                //});
                //fields.Add(new Field()
                //{
                //    Column = "Baseline",
                //    Title = "Baseline",
                //    Typ = FieldTyp.Text,
                //    CSS = "col-12 col-lg-4",
                //    Description = "",
                //    OnDisplay = new FieldDisplay(true, false, false, false),
                //});
                //fields.Add(new Field()
                //{
                //    Column = "Target",
                //    Title = "Target",
                //    Typ = FieldTyp.Text,
                //    CSS = "col-12 col-lg-4",
                //    Description = "",
                //    OnDisplay = new FieldDisplay(true, false, false, false),
                //});
                //fields.Add(new Field()
                //{
                //    Column = "Ist-Wert",
                //    Title = "Ist-Wert",
                //    Typ = FieldTyp.Text,
                //    CSS = "col-12 col-lg-4",
                //    Description = "",
                //    OnDisplay = new FieldDisplay(true, false, false, false),
                //});

                //fields.Add(new Field()
                //{
                //    Column = "Schwellenwerte",
                //    Title = "Schwellenwerte",
                //    Typ = FieldTyp.Text,
                //    CSS = "col-12 col-lg-4",
                //    Description = "",
                //    OnDisplay = new FieldDisplay(true, false, false, false),
                //});
                //fields.Add(new Field()
                //{
                //    Column = "Gewichtung",
                //    Title = "Gewichtung",
                //    Typ = FieldTyp.Text,
                //    CSS = "col-12 col-lg-4",
                //    Description = "",
                //    OnDisplay = new FieldDisplay(true, false, false, false),
                //});
                //fields.Add(new Field()
                //{
                //    Column = "Trend",
                //    Title = "Trend",
                //    Typ = FieldTyp.Text,
                //    CSS = "col-12 col-lg-4",
                //    Description = "",
                //    OnDisplay = new FieldDisplay(true, false, false, false),
                //});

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
                    Typ = FieldTyp.CheckListBox,
                    CSS = "col-12 col-lg-6",
                    Description = "Was ist abgedeckt.",
                    OnDisplay = new FieldDisplay(true, false, false, false),
                    LabelCSS = "text-success",
                });

                fields.Add(new Field()
                {
                    Column = "Out-of-Scope",
                    Title = "Out-of-Scope",
                    Typ = FieldTyp.CheckListBox,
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
                    Column = "BSC",
                    Title = "Perspektive",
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
