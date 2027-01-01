using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_Cost : BaseItemType, IItemType
    {
        public ItemType_Cost()
        {
            // Original 
            Name = "Cost";
            Title = "Ausgaben";
            Description = "";
            this.HtmlIcon = "";
            this.Order = 1;
            this.InSubNavigation = false;

            this.IsPathElement = false;
            this.AppItemType = false;

            // Related ItemTypes for Search 
            RelatedItemTypes = new() { new() { ItemType = "FixedBudget" } };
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
                    Title = "Beschreibung",
                    Typ = FieldTyp.Markdown,
                    CSS = "col-12 col-xl-7",
                    Description = "Der Verwendungszweck dieses Budgets",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });
                fields.Add(new Field()
                {
                    Column = "Budget",
                    Title = "Budget",
                    Typ = FieldTyp.Money,
                    CSS = "col-12 col-xl-5",
                    Description = "",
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
                    OnDisplay = new() {Add = true, Edit = false, Table = false, Related = false},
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
                    CSS = "col-12 col-lg-4",
                    Description = "",
                });

                fields.Add(new Field()
                {
                    Column = "Ende",
                    Title = "Ende",
                    Typ = FieldTyp.Date,
                    CSS = "col-12 col-lg-4",
                    Description = "",
                });

                fields.Add(new Field()
                {
                    Column = "Owner",
                    Title = "Owner",
                    Typ = FieldTyp.Select,
                    ItemType = "User",
                    CSS = "col-12 col-lg-4",
                    Description = "Verantwortlicher für das Budget",
                });

           
            }


            if (view == "converted")
            {
                fields.Add(new Field()
                {
                    Column = "Content",
                    Title = "Inhalt",
                    Typ = FieldTyp.TextArea,
                    CSS = "col-12 col-lg-8"
                });

                fields.Add(new Field()
                {
                    Column = "Status",
                    Title = "Status",
                    Typ = FieldTyp.Status,
                    CSS = "col-12 col-lg-4",
                    DefaultValue = "neu",
                    Items = new List<string>() { "neu", "in Bearbeitung", "abgeschlossen" }
                });

                fields.Add(new Field()
                {
                    Column = "Owner",
                    Title = "Bearbeiter",
                    Typ = FieldTyp.Select,
                    ItemType = "User",
                    Association = AssociationTyp.Association,
                    CSS = "col-12 col-md-6 col-xxl-3"
                });

                fields.Add(new Field()
                {
                    Column = "Datum",
                    Title = "Datum",
                    Typ = FieldTyp.Date,
                    CSS = "col-12 col-md-6 col-xxl-3"
                });

                fields.Add(new Field()
                {
                    Column = "Value",
                    Title = "Betrag",
                    Typ = FieldTyp.Text,
                    Extension = "EUR",
                    CSS = "col-12 col-md-6 col-xxl-3"
                });

                fields.Add(new Field()
                {
                    Column = "InvoiceNo",
                    Title = "Rechnung Nr.",
                    Typ = FieldTyp.Text,
                    CSS = "col-12 col-md-6 col-xxl-3"
                });

                fields.Add(new Field()
                {
                    Column = "-buchhaltung-",
                    Title = "Buchhaltung",
                    Typ = FieldTyp.HR,
                    CSS = "col-12"
                });

                fields.Add(new Field()
                {
                    Column = "Kostenart",
                    Title = "Kostenart",
                    Typ = FieldTyp.Text,
                    CSS = "col-12 col-lg-4",
                    Description = "Kostenart im Controlling."
                });

                fields.Add(new Field()
                {
                    Column = "Kostenstelle",
                    Title = "Kostenstelle",
                    Typ = FieldTyp.Text,
                    CSS = "col-12 col-lg-4",
                    Description = "Kostenstelle im Controlling."
                });

                fields.Add(new Field()
                {
                    Column = "Kostenträger",
                    Title = "Kostenträger",
                    Typ = FieldTyp.Text,
                    CSS = "col-12 col-lg-4",
                    Description = "Kostenträger im Controlling."
                });

                fields.Add(new Field()
                {
                    Column = "-zuordnung-",
                    Title = "Zuordnung",
                    Typ = FieldTyp.HR,
                    CSS = "col-12"
                });

                fields.Add(new Field()
                {
                    Column = "Product",
                    Title = "Produkt",
                    Typ = FieldTyp.Select,
                    ItemType = "Product",
                    Association = AssociationTyp.Association,
                    CSS = "col-12 col-md-6 col-xxl-3",
                    Description = "Zuordnung zum Produkt"
                });

                fields.Add(new Field()
                {
                    Column = "Project",
                    Title = "Projekt",
                    Typ = FieldTyp.Select,
                    ItemType = "Project",
                    Association = AssociationTyp.Association,
                    CSS = "col-12 col-md-6 col-xxl-3",
                    Description = "Zuordnung zum Projekt"
                });

                fields.Add(new Field()
                {
                    Column = "Campagin",
                    Title = "Kampagne",
                    Typ = FieldTyp.Select,
                    ItemType = "Campagin",
                    Association = AssociationTyp.Association,
                    CSS = "col-12 col-md-6 col-xxl-3",
                    Description = "Zuordnung zu einer Marketing Kampagne"
                });

                fields.Add(new Field()
                {
                    Column = "Contract",
                    Title = "Vertrag",
                    Typ = FieldTyp.Select,
                    ItemType = "Contract",
                    Association = AssociationTyp.Association,
                    CSS = "col-12 col-md-6 col-xxl-3",
                    Description = "Zuordnung zu einem Vertrag"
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
