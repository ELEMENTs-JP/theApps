using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_Chapter : BaseItemType, IItemType
    {
        public ItemType_Chapter()
        {
            Name = "Chapter";
            Title = "Chapter";
            this.InSubNavigation = true;
            this.Order = 3;
            Description = "";
            this.IsPathElement = false;
            this.AppItemType = false;
            this.HtmlIcon = "";

            // Related ItemTypes for Search 
            RelatedItemTypes = new() { new() { ItemType = "Book" }, new() { ItemType = "Storyline" }, new() { ItemType = "Passage" } };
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
                Column = "Nr",
                Title = "Kapitel Nr.",
                Typ = FieldTyp.Text,
                CSS = "col-12 col-lg-3",
                Description = "Nr. des Kapitels",
                OnDisplay = new FieldDisplay(true, true, false, false),
            });

            fields.Add(new Field()
            {
                Column = "Handlungsstrang",
                Title = "Handlungsstrang",
                Typ = FieldTyp.Text,
                CSS = "col-12 col-lg-9",
                Description = "Handlungsstrang",
                OnDisplay = new FieldDisplay(true, true, false, false),
            });


            fields.Add(new Field()
            {
                Column = "Typ",
                Title = "Typ",
                Typ = FieldTyp.TextBlock,
                CSS = "col-12 col-lg-4",
                Description = "Der Typ des Kapitels",
                OnDisplay = new FieldDisplay(true, false, true, true),
            });
            fields.Add(new Field()
            {
                Column = "Teil",
                Title = "Teil",
                Typ = FieldTyp.TextBlock,
                CSS = "col-12 col-lg-4",
                Description = "Der zugeordnete Teil im Buch",
                OnDisplay = new FieldDisplay(true, false, true, true),
            });
            fields.Add(new Field()
            {
                Column = "Akt",
                Title = "Akt",
                Typ = FieldTyp.TextBlock,
                CSS = "col-12 col-lg-4",
                Description = "Der zugeordnete Akt",
                OnDisplay = new FieldDisplay(true, false, true, true),
            });

            fields.Add(new Field()
            {
                Column = "-inh-",
                Title = "Inhalt",
                Typ = FieldTyp.HR,
                CSS = "col-12"
            });

            fields.Add(new Field()
            {
                Column = "Inhalt",
                Title = "Plot",
                Typ = FieldTyp.Markdown,
                CSS = "col-12 col-lg-6",
                Description = "Wie sieht die Story dieses Buches aus?",
                OnDisplay = new FieldDisplay(true, true, false, false),
            });

            fields.Add(new Field()
            {
                Column = "Background",
                Title = "Background",
                Typ = FieldTyp.Markdown,
                CSS = "col-12 col-lg-6 ",
                Description = "Wie sieht der Hintergrund dieses Buches aus?",
                OnDisplay = new FieldDisplay(true, true, false, false),
            });


            //fields.Add(new Field()
            //{
            //    Column = "-z-",
            //    Title = "Metadaten",
            //    Typ = FieldTyp.HR,
            //    CSS = "col-12"
            //});

            //fields.Add(new Field()
            //{
            //    Column = "Datum",
            //    Title = "gepl. Veröffentlichung",
            //    Typ = FieldTyp.Date,
            //    CSS = "col-12 col-lg-4",
            //    Description = "Wann ist die Veröffentlichung geplant?",
            //});

            //fields.Add(new Field()
            //{
            //    Column = "Genre",
            //    Title = "Genre",
            //    Typ = FieldTyp.Text,
            //    CSS = "col-12 col-lg-4",
            //    Description = "",
            //});

            //fields.Add(new Field()
            //{
            //    Column = "Keyword",
            //    Title = "Stichpunkte",
            //    Typ = FieldTyp.Text,
            //    CSS = "col-12 col-lg-4",
            //    Description = "",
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
                Typ = FieldTyp.ListBox,
                CSS = "col-12 col-lg-6",
                Description = "Was ist abgedeckt.",
                OnDisplay = new FieldDisplay(true, false, false, false),
                LabelCSS = "text-success",
            });

            fields.Add(new Field()
            {
                Column = "Out-of-Scope",
                Title = "Out-of-Scope",
                Typ = FieldTyp.ListBox,
                CSS = "col-12 col-lg-6",
                Description = "Was ist nicht abgedeckt.",
                OnDisplay = new FieldDisplay(true, false, false, false),
                LabelCSS = "text-danger",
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
