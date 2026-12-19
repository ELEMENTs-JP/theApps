using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_User : BaseItemType, IItemType
    {
        public ItemType_User()
        {
            Name = "User";
            this.Title = "Nutzer";
            InSubNavigation = false;
            Typ = ItemTypeTyp.User;
            this.Order = 2;
        }


        public override async Task<List<IItemType>> GetItemTypes(AssociationTyp ast = AssociationTyp.Association)
        {
            List<IItemType> ItemTypes = new List<IItemType>();

            if (ast == AssociationTyp.Related)
            {
                ItemTypes.Add(new ItemType_Favorite());
            }

            if (ast == AssociationTyp.Children)
            {
                ItemTypes.Add(new ItemType_Permission());
            }
            if (ast == AssociationTyp.Default)
            {

            }
            return ItemTypes;
        }
        public override async Task<List<IField>> GetFields(string view = "")
        {
            // Fields 
            List<IField> Fields = new List<IField>();

            if (view == "NewConfig")
            {
                Fields.Add(new Field()
                {
                    Column = "News-Search-Topics-include",
                    Title = "Suchebegriffe (inkludiert)",
                    Typ = FieldTyp.ListBox,
                    CSS = "col-12 col-lg-4",
                    Orientation = Orientation.Floating,
                    Description = "Was ist abgedeckt.",
                    OnDisplay = new FieldDisplay(true, false, false, false),
                    LabelCSS = "text-success",
                });

                Fields.Add(new Field()
                {
                    Column = "News-Search-Topics_exclude",
                    Title = "Suchebegriffe (exkludiert)",
                    Typ = FieldTyp.ListBox,
                    CSS = "col-12 col-lg-4",
                    Orientation = Orientation.Floating,
                    Description = "Was soll entfernt werden.",
                    OnDisplay = new FieldDisplay(true, false, false, false),
                    LabelCSS = "text-danger",
                });

                Fields.Add(new Field()
                {
                    Column = "Top-News-Search-Topics",
                    Title = "Wichtige News",
                    Typ = FieldTyp.ListBox,
                    CSS = "col-12 col-lg-4",
                    Orientation = Orientation.Floating,
                    Description = "Was soll entfernt werden.",
                    OnDisplay = new FieldDisplay(true, false, false, false),
                });
            }
            
            if (view == "" || view == "init" || view == "all")
            {
                Fields.Add(new Field() { Title = "Nutzer", Typ = FieldTyp.HR });
                Fields.Add(new Field() { Title = "E-Mail", Typ = FieldTyp.Email, Column = "Mail", CSS = " col-12 col-md-6 col-lg-6 " });

                Fields.Add(new Field()
                {
                    Title = "Password",
                    Typ = FieldTyp.Password,
                    Column = "Password",
                    DefaultValue = "Password",
                    OnDisplay = new FieldDisplay(false, false, false, false),
                    CSS = " col-12 col-md-6 col-lg-6 "
                });

                Fields.Add(new Field()
                {
                    Column = "User",
                    Title = "Mitarbeiter",
                    Typ = FieldTyp.Select,
                    ItemType = "Employee",
                    CSS = " col-12 col-md-6 col-lg-6 ",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });

                Fields.Add(new Field()
                {
                    Title = "Administrator",
                    Typ = FieldTyp.CheckBox,
                    Column = "IsAdmin",
                    DefaultValue = "false",
                    CSS = " col-12 col-md-6 col-lg-6 "
                });
                Fields.Add(new Field()
                {
                    Title = "Aktiv",
                    Typ = FieldTyp.CheckBox,
                    Column = "IsActive",
                    DefaultValue = "true",
                    CSS = " col-12 col-md-6 col-lg-6 "
                });


                Fields.Add(new Field()
                {
                    Title = "Wallpaper",
                    Typ = FieldTyp.Text,
                    Column = "Wallpaper",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                    CSS = " col-12 col-md-12 col-lg-12 "
                });
            }

            return Fields;
        }
    }
}
