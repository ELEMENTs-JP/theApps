using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    public class  ItemType_Principal : BaseItemType, IItemType
    {
        public ItemType_Principal()
        {
            this.Name = "Principal";
            this.Title = "Mandant";
            this.Order = 1;

            // this.RelatedItemTypes = new() { new() { ItemType = "Element" } };
            //this.ExcludedItemTypes = new() { new() { ItemType = "User" } };
        }

        public override async Task<List<IEditView>> GetViews(string typ = "")
        {
            List<IEditView> Views = new();

            Views.Add(new EditView()
            {
                Name = "Leitbild",
                Title = "Leitbild",
                Description = "Das Leitbild des Unternehmens",
            });

            return Views;
        }
        public override async Task<List<IItemType>> GetItemTypes(AssociationTyp ast = AssociationTyp.Association)
        {
            List<IItemType> ItemTypes = new List<IItemType>();

            // ItemTypes 
            if (ast == AssociationTyp.Children)
            { 
                ItemTypes.Add(new ItemType_User());
            }

            return ItemTypes;
        }
        public override async Task<List<IField>> GetFields(string view = "")
        {
            List<IField> Fields = new();

            if (view == "" || view == "init" || view == "all")
            { 
            Fields.Add(new Field()
            {
                Title = "Aktiv",
                Typ = FieldTyp.CheckBox,
                Column = "IsActive",
                DefaultValue = "true",
                CSS = " col-12 col-md-6 col-lg-6 "
            });
            }

            if (view == "Leitbild")
            {
                Fields.Add(new Field()
                {
                    Title = "Geschäftsmodell",
                    Typ = FieldTyp.Markdown,
                    Column = "Model",
                    LabelCSS = "h2",
                    CSS = " col-12 col-md-6 col-lg-6  border-start border-3 border-white "
                });
                Fields.Add(new Field()
                {
                    Title = "Unternehmenskontext",
                    Typ = FieldTyp.Markdown,
                    Column = "Kontext",
                    LabelCSS = "h2",
                    CSS = " col-12 col-md-6 col-lg-6  border-start border-3 border-white "
                });

                Fields.Add(new Field()
                {
                    Title = "Vision",
                    Typ = FieldTyp.Markdown,
                    Column = "Vision",
                    LabelCSS = "h2",
                    CSS = " col-12 col-md-4 col-lg-4 border-start border-3 border-white "
                });
                Fields.Add(new Field()
                {
                    Title = "Mission",
                    Typ = FieldTyp.Markdown,
                    Column = "Mission",
                    LabelCSS = "h2",
                    CSS = " col-12 col-md-4 col-lg-4 border-start border-3 border-white "
                });
                Fields.Add(new Field()
                {
                    Title = "Values",
                    Typ = FieldTyp.Markdown,
                    Column = "Values",
                    LabelCSS = "h2",
                    CSS = " col-12 col-md-4 col-lg-4 border-start border-3 border-white "
                });
            }

            return Fields;
        }
    }
}
