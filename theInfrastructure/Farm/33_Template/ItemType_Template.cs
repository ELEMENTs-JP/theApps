using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    public class  ItemType_Template : BaseItemType, IItemType
    {
        ISqlDatabaseService sqlService;
        IDTO Item { get; set; }
        public ItemType_Template(IDTO dto, ISqlDatabaseService sql)
        {
            sqlService = sql;
            Item = dto;

            this.Name = dto.Title;
            this.Title = dto.Title;
            this.Group = dto["Group"].ToSecureString();
            this.InSubNavigation = dto["InSubNavigation"].ToSecureBool();
            this.Typ = dto["ItemTypeTyp"].ToSecureString().ToEnumOrDefault<ItemTypeTyp>(ItemTypeTyp.Item);
            this.Description = dto["Description"].ToSecureString();
            this.AppItemType = dto["AppItemType"].ToSecureBool();
            this.IsPathElement = dto["IsPathElement"].ToSecureBool();
            this.ShowViewerInEditArea = dto["ShowViewerInEditArea"].ToSecureBool();
            this.Color = dto["Color"].ToSecureString();

            // Navigation 
            this.Line = dto["Line"].ToSecureBool();
            this.Order = dto["Order"].ToSecureInt();
        }

        public override async Task<List<IItemType>> GetItemTypes(AssociationTyp ast = AssociationTyp.Association)
        {
            List<IItemType> ItemTypes = new List<IItemType>();

            // ItemTypes 
            if (sqlService == null)
                return ItemTypes;

            // Query 
            IQueryParameter query = new QueryParameter();
            query.Matchcode = string.Empty;
            query.MasterGUID = sqlService.MasterGUID;
            query.ItemType = "ItemType";
            IQueryResult result = await sqlService.GetRelatedItems(Item, "ItemType", ast);

            // Iteration 
            foreach (IDTO it in result.Items)
            {
                IItemType itemtype = new ItemType_Template(it, sqlService);
                ItemTypes.Add(itemtype);
            }

            if (ItemTypes.Count == 0)
            {
                ItemTypes = await base.GetItemTypes(ast);
            }

            return ItemTypes;
        }
        public override async Task<List<IField>> GetFields(string view = "")
        {
            List<IField> Fields = new();

            // Fields 
            if (sqlService == null)
                return Fields;

            // Query 
            IQueryParameter query = new QueryParameter();
            query.Matchcode = string.Empty;
            query.MasterGUID = sqlService.MasterGUID;
            query.ItemType = "Field";
            // Fields 
            IQueryResult result = await sqlService.GetRelatedItems(Item, "Field", AssociationTyp.Children);

            // Iteration 
            foreach (IDTO it in result.Items)
            {
                IField field = new Field();
                field.Title = it.Title;
                field.Column = it["Column"].ToSecureString();
                field.CSS = it["CSS"].ToSecureString();
                field.Typ = (FieldTyp)Enum.Parse(typeof(FieldTyp), it["Typ"].ToSecureString());
                field.Description = it["Description"].ToSecureString();

                Fields.Add(field);
            }

            return Fields;
        }

       
    }
}
