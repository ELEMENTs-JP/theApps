using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public enum StoryTyp { Saga, Epic, UserStory, Bug }
    public class ItemType_Story : BaseItemType, IItemType
    {
        private StoryTyp typ = default;

        public ItemType_Story(StoryTyp Typ)
        {
            Name = Typ.ToString();
            Title = Typ.ToString();
            this.InSubNavigation = true;

            if (Typ == StoryTyp.Saga)
            {
                this.Order = 10;
                this.InSubNavigation = false;
                this.Line = true;

                // Related ItemTypes for Search 
                RelatedItemTypes = new() { new() { ItemType = "Product" }, new() { ItemType = "Feature" } };
            }
            else if (Typ == StoryTyp.Epic)
            {
                this.Order = 11;
                this.InSubNavigation = false;

                // Related ItemTypes for Search 
                RelatedItemTypes = new() { new() { ItemType = "Product" }, new() { ItemType = "Feature" }, new() { ItemType = "Saga" } };
            }
            else if (Typ == StoryTyp.UserStory)
            {
                this.Order = 12;
                this.Title = "User Story";

                // Related ItemTypes for Search 
                RelatedItemTypes = new() { new() { ItemType = "Feature" }, new() { ItemType = "Epic" } };
            }
            else if (Typ == StoryTyp.Bug)
            {
                this.Order = 13;

                // Related ItemTypes for Search 
                RelatedItemTypes = new() { new() { ItemType = "Product" }, new() { ItemType = "Feature" }, new() { ItemType = "UserStory" } };
            }

            Description = "";
            this.HtmlIcon = "";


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
                Column = "Story",
                Title = "Story",
                Typ = FieldTyp.Markdown,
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
