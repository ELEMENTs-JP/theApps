using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    public class  ItemType_Audio : BaseItemType, IItemType
    {
        public ItemType_Audio()
        {
            Name = "Audio";
            Title = "Audio";
            Icon = Icon.Audio;
            Typ = ItemTypeTyp.Audio;
            this.Order = 15;
        }

        public override async Task<List<IField>> GetFields(string view = "")
        {
            // Fields 
            List<IField> Fields = new List<IField>();
     // Description 
            Fields.AddRange(Field.DefaultFields(DefaultFieldTypes.Description));
            // Music 
            Fields.AddRange(Field.DefaultFields(DefaultFieldTypes.Music));

            // Files 
            Fields.AddRange(Field.DefaultFields(DefaultFieldTypes.File));

       

            return Fields;
        }

    }
}
