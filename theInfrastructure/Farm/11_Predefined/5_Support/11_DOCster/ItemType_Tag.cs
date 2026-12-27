using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_Tag : BaseItemType, IItemType
    {
        public ItemType_Tag()
        {
            Name = "Tag";
            Title = "Tag";
            this.Typ = ItemTypeTyp.Hierarchy;
            this.InSubNavigation = false;

            this.Order = 12;
            this.ShowInTaskBarNavigation = false;
        }

        // ItemTypes 
        public override async Task<List<IItemType>> GetItemTypes(AssociationTyp ast = AssociationTyp.Association)
        {
            List<IItemType> ItemTypes = new();

            if (ast == AssociationTyp.Children)
            {
                ItemTypes.Add(new ItemType_Tag());
            }

            return ItemTypes;
        }

        public override async Task<List<IField>> GetFields(string view = "")
        {
            // Fields 
            List<IField> Fields = new List<IField>();

          

            // Description 
            Fields.AddRange(Field.DefaultFields(DefaultFieldTypes.Description));


            Fields.Add(new Field()
            {
                Title = "Struktur",
                Typ = FieldTyp.HR,
                Column = "-s-",
                CSS = " col-12 ",
                OnDisplay = new() { Add = false, Edit = true, Table = false, Related = false },
            });
            Fields.Add(new Field()
            {
                Title = "Haupteintrag",
                Typ = FieldTyp.CheckBox,
                Column = "IsMainItem",
                CSS = " col-12 col-md-12 col-lg-12  col-xl-12 ",
                TrueText = "Haupteintrag",
                FalseText = "Nebeneintrag",
                OnDisplay = new() { Add = false, Edit = true, Table = false, Related = false },
            });

            return Fields;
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
