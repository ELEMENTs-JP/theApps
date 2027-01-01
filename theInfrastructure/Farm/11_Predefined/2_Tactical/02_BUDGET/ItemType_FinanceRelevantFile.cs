using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_FinanceRelevantFile : BaseItemType, IItemType
    {
        public ItemType_FinanceRelevantFile()
        {
            Name = "FinanceRelevantFile"; // Search !! 
            Title = "Relevante Finanzdateien";
            //Group = "Dateien";
            Typ = ItemTypeTyp.File;
            Icon = Icon.File;
            this.Order = 21;
            Description = "Relevante Finanzdateien enthalten Informationen über finanzielle Vorgänge.";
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
