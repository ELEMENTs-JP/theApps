using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public enum HRLevel { Unternehmen, Abteilung, Team }
    public class ItemType_Level : BaseItemType, IItemType
    {
        private HRLevel level = default;
        public ItemType_Level(HRLevel level)
        {
            Name = level.ToString();
            Title = level.ToString();
            this.level = level;
            Description = "";

            // Related ItemTypes for Search 
            if(level == HRLevel.Unternehmen)
            {
                this.Order = 1;
                this.InSubNavigation = false;
                RelatedItemTypes = new() { new() { ItemType = "Abteilung" } };
            }
            else if (level == HRLevel.Abteilung)
            {
                this.Order = 2;
                this.InSubNavigation = true;
                RelatedItemTypes = new() { new() { ItemType = "Unternehmen" } };
                RelatedItemTypes = new() { new() { ItemType = "Team" } };
            }
            else if (level == HRLevel.Team)
            {
                this.Order = 3;
                this.InSubNavigation = true;
                RelatedItemTypes = new() { new() { ItemType = "Abteilung" } };
                RelatedItemTypes = new() { new() { ItemType = "Employee" } };
            }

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


            if (level == HRLevel.Unternehmen)
            {
                fields.Add(new Field()
                {
                    Column = "Owner",
                    Title = "Geschäftsleitung",
                    Typ = FieldTyp.Select,
                    ItemType = "User",
                    CSS = "col-12 col-lg-4",
                });
            }
            else if (level == HRLevel.Abteilung)
            {
                fields.Add(new Field()
                {
                    Column = "Owner",
                    Title = "Abteilungsleitung",
                    Typ = FieldTyp.Select,
                    ItemType = "User",
                    CSS = "col-12 col-lg-4",
                });
                fields.Add(new Field()
                {
                    Column = "Unternehmen",
                    Title = "Unternehmen",
                    Typ = FieldTyp.Select,
                    ItemType = "Unternehmen",
                    CSS = "col-12 col-lg-4",
                });

            }
            else if (level == HRLevel.Team)
            {
                fields.Add(new Field()
                {
                    Column = "Owner",
                    Title = "Teamleitung",
                    Typ = FieldTyp.Select,
                    ItemType = "User",
                    CSS = "col-12 col-lg-4",
                });
                fields.Add(new Field()
                {
                    Column = "Abteilung",
                    Title = "Abteilung",
                    Typ = FieldTyp.Select,
                    ItemType = "Abteilung",
                    CSS = "col-12 col-lg-4",
                });
            }

            fields.Add(new Field()
            {
                Column = "Farbe",
                Title = "Farbe",
                Typ = FieldTyp.Color,
                CSS = "col-12 col-lg-4"
            });

            fields.Add(new Field()
            {
                Column = "-",
                Title = "Scope",
                Typ = FieldTyp.HR,
                CSS = "col-12"
            });


            fields.Add(new Field()
            {
                Column = "Background",
                Title = "Auftrag und Funktion",
                Typ = FieldTyp.TextArea,
                CSS = "col-12",
                Description = "Wie sieht der Auftrag bzw. die Funktion aus?",
                OnDisplay = new FieldDisplay(true, true, false, false),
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
