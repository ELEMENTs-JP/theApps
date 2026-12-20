using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public enum BudgetLevel { GlobalBudget, FixedBudget, VirtualBudget }
    public class ItemType_Budget : BaseItemType, IItemType
    {
        private BudgetLevel level = default;
        public ItemType_Budget(BudgetLevel Level)
        {
            // Original 
            Name = "Budget";
            Title = "Budget";

            this.level = Level;
            Name = Level.ToString();
            Title = Level.ToString();
            
            Description = "";
            this.HtmlIcon = "";

            switch (level)
            {
                case BudgetLevel.GlobalBudget:
                    {
                        this.Title = "Globales Budget";
                        this.Order = 1;
                        this.InSubNavigation = false;

                        this.IsPathElement = true;
                        this.AppItemType = true;

                        // Related ItemTypes for Search 
                        RelatedItemTypes = new() { new() { ItemType = "FixedBudget" } };
                        break;
                    }
                case BudgetLevel.FixedBudget:
                    {
                        this.Title = "Fixiertes Budget";
                        this.Order = 2;
                        this.InSubNavigation = true;
                        this.IsPathElement = false;
                        this.AppItemType = false;

                        // Related ItemTypes for Search 
                        RelatedItemTypes = new() { new() { ItemType = "GlobalBudget" }, new() { ItemType = "VirtualBudget" } };
                        break;
                    }
                case BudgetLevel.VirtualBudget:
                    {
                        this.Title = "Virtuelles Budget";
                        this.Order = 3;
                        this.InSubNavigation = true;
                        this.IsPathElement = false;
                        this.AppItemType = false;

                        // Related ItemTypes for Search 
                        RelatedItemTypes = new() { new() { ItemType = "FixedBudget" } };
                        break;
                    }
                default:
                    {
                        break;
                    }
            }

            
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
                    Description = "Der Verwendungszweck dieses Budgets",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });
                fields.Add(new Field()
                {
                    Column = "Budget",
                    Title = "Budget",
                    Typ = FieldTyp.Money,
                    CSS = "col-12 col-xl-5",
                    Description = "",
                    OnDisplay = new FieldDisplay(true, true, true, false),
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
                    Column = "Start",
                    Title = "Start",
                    Typ = FieldTyp.Date,
                    CSS = "col-12 col-lg-4",
                    Description = "",
                });

                fields.Add(new Field()
                {
                    Column = "Ende",
                    Title = "Ende",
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
                    Description = "Verantwortlicher für das Budget",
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
