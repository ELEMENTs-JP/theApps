using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    public class  ItemType_Appointment : BaseItemType, IItemType
    {
        public ItemType_Appointment()
        {
            Name = "Appointment";
            Title = "Termin";
            Description = "Termine schaffen klare Tagesstrukturen, verhindern Überschneidungen und schützt die Fokuszeiten für wichtige Aufgaben. So bleibt der Tag planbar, Deadlines werden zuverlässig eingehalten und unnötiger Zeitdruck entfällt.";
            Icon = Icon.Calendar;
            Typ = ItemTypeTyp.Appointment;
            this.Order = 2;
        }

        // ItemTypes 
        public override async Task<List<IItemType>> GetItemTypes(AssociationTyp ast = AssociationTyp.Association)
        {
            List<IItemType> ItemTypes = new();


            if (ast == AssociationTyp.Related)
            {
                ItemTypes.Add(new ItemType_Task());
            }
            if (ast == AssociationTyp.Children)
            {
                ItemTypes.Add(new ItemType_Checklist());
            }

            if (ast == AssociationTyp.Default)
            {
                ItemTypes.Add(new ItemType_Comment());
                ItemTypes.Add(new ItemType_File());
            }

            return ItemTypes;
        }

        public override async Task<List<IField>> GetFields(string view = "")
        {
            // Fields 
            List<IField> Fields = new List<IField>();

            // Performance 
            Fields.AddRange(Field.DefaultFields(DefaultFieldTypes.Appointment));

            // Description 
            Fields.AddRange(Field.DefaultFields(DefaultFieldTypes.Description));
            
            return Fields;
        }
        public override async Task<List<IField>> GetSettings(string view = "")
        {
            List<IField> Fields = new();


            // ShowWeekend 
            Fields.Add(new Field()
            {
                Title = "Wochenende anzeigen",
                Typ = FieldTyp.CheckBox,
                Column = "ShowWeekend",
                CSS = " col-12 col-md-12 col-lg-12 col-xl-12 ",
                OnDevice = DeviceDisplay.Desktop,
                OnDisplay = new() { Add = true, Edit = true, Table = false, Related = false },
                TrueText = "Wochenende (Sa., So.) wird angezeigt",
                FalseText = "ausgeblendet",
                Description = "Legt fest, ob das Wochenende in der Wochenansicht angezeigt wird"
            });
            Fields.Add(new Field()
            {
                Title = "Beschreibung",
                Typ = FieldTyp.Markdown,
                Column = "Description",
                CSS = " col-12 col-md-12 col-lg-12 col-xl-12 ",
                OnDevice = DeviceDisplay.Desktop,
                OnDisplay = new() { Add = true, Edit = true, Table = false, Related = false },
                Description = "Legt eine allgemeine Beschreibung des Kalenders fest"
            });
    

            return Fields;
        }

    }
}
