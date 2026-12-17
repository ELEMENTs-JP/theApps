using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    public class  ItemType_Reminder : BaseItemType, IItemType
    {
        public ItemType_Reminder()
        {
            Name = "Reminder";
            Title = "Erinnerung";
            Icon = Icon.Reminder;
            Typ = ItemTypeTyp.Appointment;
            this.Order = 5;
        }

        public override async Task<List<IField>> GetFields(string view = "")
        {
            // Fields 
            List<IField> Fields = new List<IField>();

            // Performance 
            Fields.AddRange(Field.DefaultFields(DefaultFieldTypes.Reminder));

            // Description 
            Fields.AddRange(Field.DefaultFields(DefaultFieldTypes.Description));
            
            return Fields;
        }

    }
}
