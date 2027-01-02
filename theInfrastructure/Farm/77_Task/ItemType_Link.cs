using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    public class  ItemType_Link : BaseItemType, IItemType
    {
        public ItemType_Link()
        {
            Name = "Link";
            Title = "Link";
            Icon = Icon.Link;
            Typ = ItemTypeTyp.Link;
            this.InSubNavigation = false;
            this.Order = 4;
        }

        public override async Task<List<IField>> GetFields(string view = "")
        {
            // Fields 
            List<IField> Fields = new List<IField>();

            Fields.Add(new Field() 
            { 
                Title = "Link", 
                Typ = FieldTyp.Url, 
                Column = "Link", 
                CSS = " col-12 col-md-6 col-lg-8 ", 
                Funktionen = new() { IsFilterable = true, IsSortable = false },
                OnDevice = DeviceDisplay.Desktop 
            });

            Fields.Add(new Field()
            {
                Title = "Datum",
                Typ = FieldTyp.Date,
                Column = "Datum",
                CSS = " col-12 col-md-6 col-lg-4 ",
                OnDisplay = new FieldDisplay(true, true, false, false),
                OnDevice = DeviceDisplay.Desktop
            });

            Fields.Add(new Field() { Title = "Beschreibung", Typ = FieldTyp.HR });
            Fields.Add(new Field()
            {
                Title = "Zusammenfassung / Information",
                Typ = FieldTyp.Markdown,
                Column = "Information",
                IsDescription = true,
                CSS = " col-12 col-md-12 col-lg-12 ",
                OnDisplay = new FieldDisplay(true, true, false, false),
                OnDevice = DeviceDisplay.Desktop
            });

            

            return Fields;
        }

    }
}
