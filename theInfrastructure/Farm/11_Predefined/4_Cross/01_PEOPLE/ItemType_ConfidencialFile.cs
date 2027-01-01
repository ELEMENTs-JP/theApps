using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    public class  ItemType_ConfidencialFile : BaseItemType, IItemType
    {
        public ItemType_ConfidencialFile()
        {
            Name = "ConfidencialFile"; // Search !!! 
            Title = "Vertrauliche Dateien";
            //Group = "Dateien";
            Typ = ItemTypeTyp.File;
            Icon = Icon.File;
            this.Order = 21;
            Description = "Vertrauliche Dateien enthalten sensible Informationen.";
            this.Line = true;
            this.IsNavigation = true;
        }

        public override async Task<List<IField>> GetFields(string view = "")
        {
            // Fields 
            List<IField> Fields = new List<IField>();

            // Description 
            Fields.AddRange(Field.DefaultFields(DefaultFieldTypes.Description));

            // Files 
            Fields.AddRange(Field.DefaultFields(DefaultFieldTypes.File));

            return Fields;
        }

    }
}
