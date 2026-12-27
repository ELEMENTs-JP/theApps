using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    public class  ItemType_QA : BaseItemType, IItemType
    {
        public ItemType_QA()
        {
            Name = "QA";
            Title = "Question & Answer";
            this.Order = 3;
            this.HtmlIcon = "<i class='bi bi-question-lg fs-3'></i>";
            this.InSubNavigation = false;
        }

        public override async Task<List<IField>> GetFields(string view = "")
        {
            // Fields 
            List<IField> Fields = new List<IField>();

            Fields.Add(new Field() { Title = "Beschreibung", Typ = FieldTyp.HR });

            Fields.Add(new Field()
            {
                Title = "Frage",
                Typ = FieldTyp.Text,
                Column = "Frage",
                CSS = " col-12 col-md-12 col-lg-12 col-xl-12 ",
                OnDisplay = new() { Add = true, Edit = true, Table = false, Related = false },
                OnDevice = DeviceDisplay.Desktop
            });

            Fields.Add(new Field() 
            { 
                Title = "Antwort", 
                Typ = FieldTyp.Markdown, 
                Column = "Note", 
                IsDescription = true,
                CSS = " col-12 col-md-12 col-lg-12 col-xl-12 ", 
                OnDisplay = new() { Add = false, Edit = true, Table = false, Related = false },
                OnDevice = DeviceDisplay.Desktop 
            });

            return Fields;
        }

    }
}
