using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_Employee : BaseItemType, IItemType
    {
        public ItemType_Employee()
        {
            Name = "Employee";
            Title = "Employee";
            this.InSubNavigation = false;
            Typ = ItemTypeTyp.User;
            this.Order = 7;
            Description = "";

            // Related ItemTypes for Search 
            RelatedItemTypes = new() { new() { ItemType = "Team" } };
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
                Title = "Rollenbeschreibung",
                Typ = FieldTyp.TextArea,
                CSS = "col-12 col-lg-8",
                Description = "Wie sieht die Rolle aus?",
                OnDisplay = new FieldDisplay(true, true, false, false),
            });

            fields.Add(new Field()
            {
                Column = "Role",
                Title = "Rolle",
                Typ = FieldTyp.Text,
                CSS = "col-12 col-lg-4",
                Description = "Definition der Rolle?",
                OnDisplay = new FieldDisplay(true, true, true, false),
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

            fields.Add(new Field()
            {
                Column = "-",
                Title = "Hierarchie",
                Typ = FieldTyp.Select,
                ItemType = "Team",
                Association = AssociationTyp.Connection,
                CSS = "col-4",
                OnDisplay = new FieldDisplay(false, false, true, false),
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
