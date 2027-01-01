using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_ProductInput : BaseItemType, IItemType
    {
        public enum ProductInputTyp { FocusGroup, Idea, Requirement, Persona, JobToBeDone }

        public ProductInputTyp Typ { get; set; }
        public ItemType_ProductInput(ProductInputTyp typ)
        {
            Name = typ.ToString();
            Title = typ.ToString();
            Typ = typ;

            Description = "";
            this.HtmlIcon = "";


            if (Typ == ProductInputTyp.FocusGroup)
            {
                this.Title = "Fokus Gruppe:n";
                this.InSubNavigation = false;
                this.Order = 31;
                this.Line = true;
            }
            if (Typ == ProductInputTyp.Idea)
            {
                this.Title = "Ideen";
                this.InSubNavigation = true;
                this.Order = 32;
            }
            if (Typ == ProductInputTyp.Requirement)
            {
                this.Title = "Anforderungen";
                this.InSubNavigation = true;
                this.Order = 33;
            }

            if (Typ == ProductInputTyp.Persona)
            {
                this.InSubNavigation = false;
                this.Order = 41;
                this.Line = true;
            }
            if (Typ == ProductInputTyp.JobToBeDone)
            {
                this.InSubNavigation = true;
                this.Title = "Job to be done";
                this.Order = 42;
            }

            // Related ItemTypes for Search 
            RelatedItemTypes = new() { new() { ItemType = "Product" }, new() { ItemType = "Feature" } };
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
                Column = "Value",
                Title = "Nutzen",
                Typ = FieldTyp.TextArea,
                CSS = "col-12 col-xl-6",
                Description = "Wie sieht der Nutzen dieses Produktes aus?",
                OnDisplay = new FieldDisplay(true, true, false, false),
            });

            fields.Add(new Field()
            {
                Column = "Datum",
                Title = "Datum",
                Typ = FieldTyp.Date,
                CSS = "col-12 col-xl-6",
                Description = "Welche Änderungen sind enthalten?",
                OnDisplay = new FieldDisplay(true, true, true, true),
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
