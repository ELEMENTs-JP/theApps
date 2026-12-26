using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    public class  ItemType_News : BaseItemType, IItemType
    {
        public ItemType_News()
        {
            Name = "News";
            Title = "Nachrichten";
            Icon = Icon.News;
            Typ = ItemTypeTyp.Information;
            this.InSubNavigation = false;
            this.Order = 21;
            this.Line = true;
            this.Group = "Information";
        }

        public override async Task<List<IField>> GetFields(string view = "")
        {
            // Fields 
            List<IField> Fields = new List<IField>();

            Fields.Add(new Field()
            {
                Title = "Teaser",
                Typ = FieldTyp.Markdown,
                Column = "Teaser",
                CSS = " col-12 col-md-6 col-lg-6 ",
                OnDevice = DeviceDisplay.Desktop,
                OnDisplay = new() { Add = true, Edit = true, Related = false, Table = false }
            });
            Fields.Add(new Field()
            {
                Title = "Image",
                Typ = FieldTyp.ImageByUrl,
                Column = "ImageUrl",
                CSS = " col-12 col-md-3 col-lg-3 ",
                OnDevice = DeviceDisplay.Desktop,
                OnDisplay = new() { Add = true, Edit = true, Related = false, Table = false }
            });
            Fields.Add(new Field()
            {
                Title = "Datum",
                Typ = FieldTyp.Date,
                Column = "Date",
                CSS = " col-12 col-md-3 col-lg-3 ",
                OnDevice = DeviceDisplay.Desktop,
                OnDisplay = new() { Add = true, Edit = true, Related = false, Table = true }
            });
       




            Fields.Add(new Field() { Title = "Zusammenfassung", Typ = FieldTyp.HR });
            Fields.Add(new Field() 
            { 
                Title = "Nachricht", 
                Typ = FieldTyp.Markdown, 
                Column = "Inhalt", 
                IsDescription = true,
                CSS = " col-12 col-md-12 col-lg-12 ", 
                OnDevice = DeviceDisplay.Desktop ,
                OnDisplay = new() { Add = true, Edit = true, Related = false, Table = false }
            });

            Fields.Add(new Field() { Title = "Quelle und Verweise", Typ = FieldTyp.HR });
            Fields.Add(new Field()
            {
                Title = "Quelle",
                Typ = FieldTyp.Url,
                Column = "Link",
                CSS = " col-12 col-md-6 col-lg-6 ",
                OnDevice = DeviceDisplay.Desktop,
                OnDisplay = new() { Add = true, Edit = true, Related = false, Table = false }
            });
         
          

            return Fields;
        }

    }
}
