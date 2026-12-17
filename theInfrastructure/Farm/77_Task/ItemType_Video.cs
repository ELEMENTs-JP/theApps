using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    public class  ItemType_Video : BaseItemType, IItemType
    {
        public ItemType_Video()
        {
            Name = "Video";
            Title = "Video";
            Typ = ItemTypeTyp.Video;
            Icon = Icon.Video;
            Description = "Ermöglicht das speichern von Videos in einer Library";
            this.Order = 14;
        }

        public override async Task<List<IField>> GetFields(string view = "")
        {
            // Fields 
            List<IField> Fields = new List<IField>();

            // Description 
            Fields.AddRange(Field.DefaultFields(DefaultFieldTypes.Description));


            // Video 
            Fields.AddRange(Field.DefaultFields(DefaultFieldTypes.Video));

            // Files 
            Fields.AddRange(Field.DefaultFields(DefaultFieldTypes.File));

            return Fields;
        }

    }
}
