using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_Feature : BaseItemType, IItemType
    {

        public ItemType_Feature()
        {
            Name = "Feature";
            Title = "Feature";
            this.InSubNavigation = true;
            this.IsPathElement = true;
            this.Order = 2;
            Description = "";
            this.HtmlIcon = "";

            // Related ItemTypes for Search 
            RelatedItemTypes = new() { new() { ItemType = "Product" }, new() { ItemType = "Epic" } };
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
                Typ = FieldTyp.Markdown,
                IsDescription = true,
                CSS = "col-12",
                Description = "Wie sieht der Nutzen dieses Produktes aus?",
                OnDisplay = new FieldDisplay(true, true, false, false),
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
