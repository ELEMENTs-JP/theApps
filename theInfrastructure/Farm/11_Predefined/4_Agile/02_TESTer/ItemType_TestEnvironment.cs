using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_TestEnvironment : BaseItemType, IItemType
    {
        public ItemType_TestEnvironment()
        {
            Name = "TestEnvironment";
            Title = "Environment";
            this.InSubNavigation = false;
            this.Order = 11;
            Description = "";
            this.IsPathElement = false;
            this.AppItemType = false;
            this.HtmlIcon = "";
            this.Line = true;

            // Related ItemTypes for Search 
            RelatedItemTypes = new() { new() { ItemType = "TestConcept" }, new() { ItemType = "TestData" }, new() { ItemType = "TestCase" } };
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
                    CSS = "col-12 col-xl-6",
                    Description = "Der Nutzen des Produktes",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });
                fields.Add(new Field()
                {
                    Column = "USP",
                    Title = "USP",
                    Typ = FieldTyp.Markdown,
                    CSS = "col-12 col-xl-6",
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
                    Column = "Start",
                    Title = "Start",
                    Typ = FieldTyp.Date,
                    CSS = "col-12 col-lg-6",
                    Description = "Beginn des Projektes",
                });
                fields.Add(new Field()
                {
                    Column = "Ende",
                    Title = "Ende",
                    Typ = FieldTyp.Date,
                    CSS = "col-12 col-lg-6",
                    Description = "Ende des Projektes (geplant)",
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
                    Description = "Typ des Projekts?",
                    DefaultValue = "Entwicklung",
                    Items = new List<string>() {
                        "Entwicklung", "Infrastruktur & Betrieb",
                        "Prozess & Organisation",
                        "Produkt- & Angebotsentwicklung",
                        "Analyse- u. Forschung" },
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
