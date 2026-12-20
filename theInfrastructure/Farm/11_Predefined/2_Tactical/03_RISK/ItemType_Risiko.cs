using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_Risiko : BaseItemType, IItemType
    {
        public ItemType_Risiko()
        {
            Name = "Risiko";
            Title = "Risiko";
            Description = "";
            this.Order = 2;
            this.InSubNavigation = true;
            this.IsPathElement = false;
            this.AppItemType = false;
            this.HtmlIcon = "";

            // Related ItemTypes for Search 
            RelatedItemTypes = new() { new() { ItemType = "Scenario" } };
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
                    Column = "Step",
                    Title = "Phase",
                    Typ = FieldTyp.TextBlock,
                    CSS = "col-12 col-xl-12",
                    Description = "",
                    OnDisplay = new FieldDisplay(true, false, true, false),
                });

                fields.Add(new Field()
                {
                    Column = "Kontext",
                    Title = "Kontext",
                    Typ = FieldTyp.Markdown,
                    CSS = "col-12 col-xl-6",
                    Description = "Der Kontext des Risikos",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });
                fields.Add(new Field()
                {
                    Column = "Inhalt",
                    Title = "Inhalt",
                    Typ = FieldTyp.Markdown,
                    CSS = "col-12 col-xl-6",
                    Description = "Identifikation des Risikos (Beschreibung)",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });

                fields.Add(new Field()
                {
                    Column = "-an-",
                    Title = "Analyse u. finanzielle Bewertung",
                    Typ = FieldTyp.HR,
                    CSS = "col-12"
                });
                fields.Add(new Field()
                {
                    Column = "Analyse",
                    Title = "Analyse",
                    Typ = FieldTyp.Markdown,
                    CSS = " col-12  ",
                    Description = "Analyse der Eintrittsvoraussetzungen des Risikos (Risikoindikatoren u. Voraussetzungen)",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });
              
                fields.Add(new Field()
                {
                    Column = "Schaden",
                    Title = "Finanzielle Schaden",
                    Typ = FieldTyp.Money,
                    CSS = " col-12 col-xl-4 ",
                    Description = "max. finanzieller Schaden",
                    OnDisplay = new FieldDisplay(true, true, true, false),
                });
                fields.Add(new Field()
                {
                    Column = "Wahrscheinlichkeit",
                    Title = "Eintrittswahrscheinlichkeit (in %)",
                    Typ = FieldTyp.Integer,
                    CSS = " col-12 col-xl-4 ",
                    Description = "max. finanzieller Schaden",
                    OnDisplay = new FieldDisplay(true, true, true, false),
                });
                fields.Add(new Field()
                {
                    Column = "Risikomaß",
                    Title = "Risikomaß (Betrag)",
                    Typ = FieldTyp.Money,
                    CSS = " col-12 col-xl-4 ",
                    Description = "bewerteter potenzieller Schaden",
                    OnDisplay = new FieldDisplay(true, true, true, false),
                });

                //fields.Add(new Field()
                //{
                //    Column = "-s-",
                //    Title = "Scope",
                //    Typ = FieldTyp.HR,
                //    CSS = "col-12"
                //});
                //fields.Add(new Field()
                //{
                //    Column = "In-Scope",
                //    Title = "In-Scope",
                //    Typ = FieldTyp.CheckListBox,
                //    CSS = "col-12 col-lg-6",
                //    Description = "Was ist abgedeckt.",
                //    OnDisplay = new FieldDisplay(true, false, false, false),
                //    LabelCSS = "text-success",
                //});

                //fields.Add(new Field()
                //{
                //    Column = "Out-of-Scope",
                //    Title = "Out-of-Scope",
                //    Typ = FieldTyp.CheckListBox,
                //    CSS = "col-12 col-lg-6",
                //    Description = "Was ist nicht abgedeckt.",
                //    OnDisplay = new FieldDisplay(true, false, false, false),
                //    LabelCSS = "text-danger",
                //});

                fields.Add(new Field()
                {
                    Column = "-kom-",
                    Title = "Kommunikation",
                    Typ = FieldTyp.HR,
                    CSS = "col-12"
                });

                fields.Add(new Field()
                {
                    Column = "Datum",
                    Title = "Veröffentlichung",
                    Typ = FieldTyp.Date,
                    CSS = "col-12 col-lg-5",
                    Description = "Datum der Kommunikation",
                });

                fields.Add(new Field()
                {
                    Column = "Owner",
                    Title = "Teilnehmer",
                    Typ = FieldTyp.Select,
                    ItemType = "User",
                    CSS = "col-12 col-lg-7",
                    Description = "Kommunikation an folgende Kollegen",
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
