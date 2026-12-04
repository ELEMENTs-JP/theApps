using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_Objective : BaseItemType, IItemType
    {

        public ItemType_Objective()
        {
            this.Name = "Objective";
            this.Title = "Objective";
            this.InSubNavigation = false;
            this.Order = 11;
            this.Description = "Qualitativ, inspirierend, ambitioniert und zeitlich begrenzt. Es beschreibt wohin die Reise geht, enthält aber keine Kennzahlen.";
            this.IsPathElement = true;
            this.AppItemType = true;
            this.HtmlIcon = "<i class='bi bi-bullseye'></i>";

            // Related ItemTypes for Search 
            RelatedItemTypes = new() { new() { ItemType = "KeyResult" }, new() { ItemType = "CheckIn" } };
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
                Column = "Result",
                Title = "Erwartete Ergebnis",
                Typ = FieldTyp.TextArea,
                CSS = "col-12",
                Description = "Wie sieht das erwartete Ergebnis dieses Ziels aus?",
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
                Title = "Zieldatum",
                Typ = FieldTyp.Date,
                CSS = "col-12 col-lg-4",
                Description = "Bis wann ist dieses Ziel zu bewirken?",
            });

            fields.Add(new Field()
            {
                Column = "-",
                Title = "Verantwortlich",
                Typ = FieldTyp.Select,
                ItemType = "User",
                CSS = "col-12 col-lg-4",
                Description = "Wer ist für die Umsetzung verantwortlich?",
            });

            fields.Add(new Field()
            {
                Column = "Ebene",
                Title = "Ebene",
                Typ = FieldTyp.DropDown,
                CSS = "col-12 col-lg-4",
                Description = "Auf welcher Unternehmensebene ist das Ziel angesiedelt?",
                DefaultValue = "Unternehmen",
                Items = new List<string>() { "Unternehmen", "Abteilung", "Team", "Personal" },
            });




            fields.Add(new Field()
            {
                Column = "-h-",
                Title = "Hierarchie",
                Typ = FieldTyp.HR,
                CSS = "col-12"
            });

            fields.Add(new Field()
            {
                Column = "-",
                Title = "Unternehmen",
                Typ = FieldTyp.Select,
                ItemType = "Unternehmen",
                CSS = "col-12 col-lg-4",
                Description = "",
            });

            fields.Add(new Field()
            {
                Column = "-",
                Title = "Abteilung",
                Typ = FieldTyp.Select,
                ItemType = "Abteilung",
                CSS = "col-12 col-lg-4",
                Description = "",
            });

            fields.Add(new Field()
            {
                Column = "-",
                Title = "Team",
                Typ = FieldTyp.Select,
                ItemType = "Team",
                CSS = "col-12 col-lg-4",
                Description = "",
            });

            //fields.Add(new Field()
            //{
            //    Column = "-v-",
            //    Title = "Verantwortung",
            //    Typ = FieldTyp.HR,
            //    CSS = "col-12"
            //});

         

            //fields.Add(new Field()
            //{
            //    Column = "-",
            //    Title = "Scope",
            //    Typ = FieldTyp.HR,
            //    CSS = "col-12"
            //});

        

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
