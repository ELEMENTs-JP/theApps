using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    public class  ItemType_File : BaseItemType, IItemType
    {
        public ItemType_File()
        {
            Name = "File";
            Title = "Dateien";
            Group = "Dateien";
            Typ = ItemTypeTyp.File;
            Icon = Icon.File;
            this.Order = 11;
            Description = "Mit dem Dateimanagement fügen Sie relevante Dokumente und Dateien direkt an eine Aufgabe an, wodurch Sie dezentrale Informationssilos auflösen, allen Beteiligten den sofortigen Zugriff auf benötigte Unterlagen ermöglichen und den Suchaufwand im operativen Tagesgeschäft nachhaltig minimieren.";
            this.Line = true;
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
