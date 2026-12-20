using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_BusinessCase : BaseItemType, IItemType
    {
        public ItemType_BusinessCase()
        {
            Name = "BusinessCase";
            Title = "Business Case";
            this.InSubNavigation = false;
            this.Order = 1;
            Description = "";
            this.IsPathElement = true;
            this.AppItemType = true;
            this.HtmlIcon = "";

            // Related ItemTypes for Search 
            //RelatedItemTypes = new() { new() { ItemType = "Feature" }, new() { ItemType = "Epic" } };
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
                    Column = "Inhalt",
                    Title = "Inhalt",
                    Typ = FieldTyp.Markdown,
                    CSS = "col-12 col-xl-8",
                    Description = "Beschreibung des Business Case",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });
                fields.Add(new Field()
                {
                    Column = "Strategy",
                    Title = "Strategy",
                    Typ = FieldTyp.Select,
                    ItemType = "Strategy",
                    CSS = "col-12 col-xl-4",
                    Description = "Zugeordnete Strategy",
                });






                fields.Add(new Field()
                {
                    Column = "Trend",
                    Title = "Trend",
                    Typ = FieldTyp.Select,
                    ItemType = "Trend",
                    CSS = "col-12 col-lg-4",
                    Description = "Zugeordneter Trend",
                });
                fields.Add(new Field()
                {
                    Column = "Topic",
                    Title = "Topic",
                    Typ = FieldTyp.Select,
                    ItemType = "Topic",
                    CSS = "col-12 col-lg-4",
                    Description = "Zugeordneter Thema",
                });
                fields.Add(new Field()
                {
                    Column = "Market",
                    Title = "Market",
                    Typ = FieldTyp.Select,
                    ItemType = "Market",
                    CSS = "col-12 col-lg-4",
                    Description = "Zugeordneter Market",
                });


                fields.Add(new Field()
                {
                    Column = "-fks-",
                    Title = "Finanzielle Kennzahlen",
                    Typ = FieldTyp.HR,
                    CSS = "col-12"
                });


                fields.Add(new Field()
                {
                    Column = "Zinssatz",
                    Title = "Zinssatz",
                    Typ = FieldTyp.Integer,
                    CSS = " col-12 col-xl-3 ",
                    Description = "kalkulatorischer Zinssatz",
                    OnDisplay = new FieldDisplay(true, true, true, false),
                });

                fields.Add(new Field()
                {
                    Column = "Investment",
                    Title = "Investitionsvolumen",
                    Typ = FieldTyp.Money,
                    CSS = " col-12 col-xl-4 ",
                    Description = "finanzielles Volumen der Investition",
                    OnDisplay = new FieldDisplay(true, true, true, false),
                });

                fields.Add(new Field()
                {
                    Column = "Nutzen",
                    Title = "finanzieller Nutzen",
                    Typ = FieldTyp.Money,
                    CSS = " col-12 col-xl-5 ",
                    Description = "finanzieller Nutzen der Investition",
                    OnDisplay = new FieldDisplay(true, true, true, false),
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
                    DefaultValue = "Innovation",
                    Items = new List<string>() { 
                        "Investition", "Kostenreduzierung", "Wachstum", 
                        "Compliance", "Instandhaltung", "Innovation" },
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
