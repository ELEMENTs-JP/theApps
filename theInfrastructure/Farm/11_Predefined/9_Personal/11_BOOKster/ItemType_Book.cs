using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_Book : BaseItemType, IItemType
    {
        public ItemType_Book()
        {
            Name = "Book";
            Title = "Book";
            this.InSubNavigation = false;
            this.Order = 1;
            Description = "";
            this.IsPathElement = false;
            this.AppItemType = true;
            this.HtmlIcon = "";

            // Related ItemTypes for Search 
            RelatedItemTypes = new() { new() { ItemType = "Storyline" }, new() { ItemType = "Chapter" } };
        }

        // Views 
        public virtual async Task<List<IEditView>> GetViews(string typ = "")
        {
            List<IEditView> Views = new();

            Views.Add(new EditView
            {
                Name = "Scope",
                Title = "Scope",
                Description = "",
                Typ = "",
            });

            return Views;
        }

        public override async Task<List<IField>> GetFields(string view = "")
        {
            // Fields 
            List<IField> fields = new List<IField>();

            if (view == "" || view == "init" || view == "all")
            {


                fields.Add(new Field()
                {
                    Column = "-z-",
                    Title = "Metadaten",
                    Typ = FieldTyp.HR,
                    CSS = "col-12"
                });

                fields.Add(new Field()
                {
                    Column = "Datum",
                    Title = "gepl. Veröffentlichung",
                    Typ = FieldTyp.Date,
                    CSS = "col-12 col-lg-4",
                    Description = "Wann ist die Veröffentlichung geplant?",
                });

                fields.Add(new Field()
                {
                    Column = "Genre",
                    Title = "Genre",
                    Typ = FieldTyp.Text,
                    CSS = "col-12 col-lg-2",
                    Description = "",
                });

                fields.Add(new Field()
                {
                    Column = "Keyword",
                    Title = "Stichpunkte",
                    Typ = FieldTyp.Text,
                    CSS = "col-12 col-lg-4",
                    Description = "",
                });

                fields.Add(new Field()
                {
                    Column = "Akte",
                    Title = "Akte",
                    Typ = FieldTyp.DropDown,
                    DefaultValue = "5",
                    Items = new List<string> {  "3", "4", "5" },
                    CSS = "col-12 col-lg-2",
                    Description = "",
                });


                fields.Add(new Field()
                {
                    Column = "-in-",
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


               
            }

            if (view == "Scope")
            {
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
