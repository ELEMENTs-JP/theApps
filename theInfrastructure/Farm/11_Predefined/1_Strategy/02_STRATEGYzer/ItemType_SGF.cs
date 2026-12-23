using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_SGF : BaseItemType, IItemType
    {
        public ItemType_SGF()
        {
            Name = "SGF";
            Title = "SGF";
            this.InSubNavigation = false;
            this.Order = 1;
            Description = "";
            this.IsPathElement = true;
            this.AppItemType = false;
            this.HtmlIcon = "";

            // Related ItemTypes for Search 
            RelatedItemTypes = new() { new() { ItemType = "Strategy" } };
        }

        // Views 
        public override async Task<List<IEditView>> GetViews(string typ = "")
        {
            List<IEditView> Views = new();

            //Views.Add(new EditView()
            //{
            //    Name = "Definition",
            //    Title = "Definition",
            //    Description = "Die Produktdefinition",
            //});

            return Views;
        }


        // Components 
        public override async Task<List<ComponentDefinition>> GetMainComponents(string typ = "", IDTO item = null)
        {
            List<ComponentDefinition> comps = new List<ComponentDefinition>();

            comps.Add(new ComponentDefinition
            {
                Namespace = "theControls",
                ClassName = "SGFDesignerComp",
                Name = "Strategisches Geschäftsfeld",
                CSS = " col-12 my-3 border rounded-2 p-2 bg-surface ",
                Group = "Strategy",
                Parameters = new Dictionary<string, object>
                { { "Item", Helper.GetBoardConfigItem("SGF") }, { "RelatedItem", item }, { "Mode", BoardMode.byRelated } }
            });

            //comps.Add(new ComponentDefinition
            //{
            //    Namespace = "theControls",
            //    ClassName = "PestelComp",
            //    Name = "PESTEL Analyse",
            //    CSS = " col-12 col-xl-6 my-3 border rounded-2 p-2 bg-surface ",
            //    Group = "Strategy",
            //    Parameters = new Dictionary<string, object>
            //    { { "Item", Helper.GetBoardConfigItem("PESTEL") }, { "RelatedItem", item }, { "Mode", BoardMode.byRelated } }
            //});
            //comps.Add(new ComponentDefinition
            //{
            //    Namespace = "theControls",
            //    ClassName = "SwotComp",
            //    Name = "SWOT Analyse",
            //    CSS = " col-12 col-xl-6 my-3 border rounded-2 p-2 bg-surface ",
            //    Group = "Strategy",
            //    Parameters = new Dictionary<string, object>
            //    { { "Item", Helper.GetBoardConfigItem("SWOT") }, { "RelatedItem", item }, { "Mode", BoardMode.byRelated } }
            //});

            return comps;
        }


        // Fields 
        public override async Task<List<IField>> GetFields(string view = "")
        {
            // Fields 
            List<IField> fields = new List<IField>();

            //if(view == "Definition" )
            //{
            //    fields.Add(new Field()
            //    {
            //        Column = "Inhalt",
            //        Title = "Inhalt",
            //        Typ = FieldTyp.ContentBox,
            //        CSS = "col-12",
            //        Description = "Die Definition des Produktes",
            //        OnDisplay = new FieldDisplay(true, true, false, false),
            //    });
            //}

            if (view == "" || view == "init")
            {
                

                fields.Add(new Field()
                {
                    Column = "Beschreibung",
                    Title = "Beschreibung",
                    Typ = FieldTyp.Markdown,
                    CSS = "col-12 col-xl-7",
                    Description = "",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });
                fields.Add(new Field()
                {
                    Column = "Kontext",
                    Title = "Kontext",
                    Typ = FieldTyp.Markdown,
                    CSS = "col-12 col-xl-5",
                    Description = "",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });

            



                fields.Add(new Field()
                {
                    Column = "-s-",
                    Title = "Scope",
                    Typ = FieldTyp.HR,
                    CSS = "col-12"
                });
                fields.Add(new Field()
                {
                    Column = "In-Scope",
                    Title = "In-Scope",
                    Typ = FieldTyp.CheckListBox,
                    CSS = "col-12 col-lg-6",
                    Description = "Was ist abgedeckt.",
                    OnDisplay = new FieldDisplay(true, false, false, false),
                    LabelCSS = "text-success",
                });

                fields.Add(new Field()
                {
                    Column = "Out-of-Scope",
                    Title = "Out-of-Scope",
                    Typ = FieldTyp.CheckListBox,
                    CSS = "col-12 col-lg-6",
                    Description = "Was ist nicht abgedeckt.",
                    OnDisplay = new FieldDisplay(true, false, false, false),
                    LabelCSS = "text-danger",
                });

                fields.Add(new Field()
                {
                    Column = "-z-",
                    Title = "Zuordnung",
                    Typ = FieldTyp.HR,
                    CSS = "col-12"
                });

                fields.Add(new Field()
                {
                    Column = "Datum",
                    Title = "Veröffentlichung",
                    Typ = FieldTyp.Date,
                    CSS = "col-12 col-lg-4",
                    Description = "",
                });

                fields.Add(new Field()
                {
                    Column = "Owner",
                    Title = "Owner",
                    Typ = FieldTyp.Select,
                    ItemType = "User",
                    CSS = "col-12 col-lg-4",
                    Description = "Verantwortlicher ",
                });

                fields.Add(new Field()
                {
                    Column = "Typ",
                    Title = "Typ",
                    Typ = FieldTyp.TextBlock,
                    CSS = "col-12 col-lg-4",
                    Description = "",
                });
            }
            


            return fields;
        }

        public override async Task<IDTO> OnCreateItem(IItemEventArgs args)
        {
            await base.OnCreateItem(args);

            // RETURN 
            return args.Item;
        }
        public override async Task<IDTO> AfterCreateItem(IItemEventArgs args)
        {
            await base.AfterCreateItem(args);

            // return 
            return args.Item;
        }

    }
}
