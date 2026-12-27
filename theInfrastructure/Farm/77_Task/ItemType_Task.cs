using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class  ItemType_Task : BaseItemType, IItemType
    {
        public ItemType_Task()
        {
            Name = "Task";
            Title = "Task";
            Icon = Icon.Task;
            this.InSubNavigation = false;
            this.Order = 1;
            this.IsPathElement = true;
            Description = "Mit einer Aufgabe erfassen und verwalten Sie alle relevanten operativen Daten Ihres Projekts, wodurch Sie Informationsverluste vermeiden, den manuellen Abstimmungsaufwand im Team spürbar reduzieren und jederzeit eine verlässliche Datenbasis für fundierte unternehmerische Entscheidungen sowie effiziente Prozessabläufe schaffen.";

            // Ki Configuration 
            this.KiConfiguration = Helper.GetKiConfig(this.Name);
        }

        // Views 
        public virtual async Task<List<IEditView>> GetViews(string typ = "")
        {
            List<IEditView> Views = new();

            //Views.Add(new EditView() { Name = "Task", Title = "Task", Typ = "", Description = "" });
            // Views.Add(new EditView() { Name = "Priorization", Title = "Priorization", Typ = "", Description = "" });
            Views.Add(new EditView() { Name = "Ownership", Title = "Ownership", Typ = "", Description = "" });
            Views.Add(new EditView() { Name = "Estimation", Title = "Estimation", Typ = "", Description = "" });
            //Views.Add(new EditView() { Name = "Checks", Title = "Validierung", Typ = "", Description = "" });

            return Views;
        }

        public override async Task<List<IField>> GetFields(string view = "")
        {
            // Fields 
            List<IField> Fields = new List<IField>();

            //if (view == "Checks")
            //{
            //    Fields.Add(new Field()
            //    {
            //        Title = "Notizen",
            //        Typ = FieldTyp.ListBox,
            //        Column = "Notizen",
            //        Description = ".",
            //        CSS = " col-12",
            //        OnDisplay = new FieldDisplay(false, false, false, false),
            //    });

            //    Fields.Add(new Field()
            //    {
            //        Title = "Notizen",
            //        Typ = FieldTyp.CheckListBox,
            //        Column = "Notizen",
            //        Description = ".",
            //        CSS = " col-12",
            //        OnDisplay = new FieldDisplay(false, false, false, false),
            //    });
            //}

            if (view == "Estimation")
            {
                // Estimation 
                Fields.Add(new Field() { Title = "Estimation", Typ = FieldTyp.HR });
                Fields.Add(new Field()
                {
                    Title = "Aufwand (h)",
                    Typ = FieldTyp.Integer,
                    Column = "Effort",
                    Extension = "h",
                    Description = "Geschätzter Aufwand in Arbeitsstunden",
                    CSS = " col-12 col-md-4 col-lg-4 ",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });

                Fields.Add(new Field()
                {
                    Title = "Budget",
                    Typ = FieldTyp.Money,
                    Column = "Budget",
                    Description = "Benötigtes Budget in EUR",
                    CSS = " col-12 col-md-4 col-lg-4 ",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });

                Fields.Add(new Field()
                {
                    Title = "Aktiv",
                    Typ = FieldTyp.CheckBox,
                    Column = "IsActive",
                    DefaultValue = "true",
                    TrueText = "Aktiv",
                    FalseText = "Inaktiv",
                    CSS = " col-12 col-md-4 col-lg-4 ",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });
            }
            
            if (view == "Ownership")
            {
                Fields.Add(new Field() { Title = "Assignment", Typ = FieldTyp.HR });
                Fields.Add(new Field()
                {
                    Title = "Owner",
                    Description = "Legt den Eigentümer der Aufgabe fest.",
                    Typ = FieldTyp.Select,
                    Association = AssociationTyp.Parents,
                    ItemType = "User",
                    Column = "Owner",
                    CSS = " col-12 col-md-4 col-lg-4 ",
                    OnDisplay = new FieldDisplay(true, true, true, false),

                });

                Fields.Add(new Field()
                {
                    Title = "Assign To",
                    Typ = FieldTyp.Select,
                    Association = AssociationTyp.Related,
                    ItemType = "User",
                    Column = "AssignTo",
                    Description = "Legt die fachliche und operative Verantwortung fest",
                    CSS = " col-12 col-md-4 col-lg-4 "
                });

                Fields.Add(new Field()
                {
                    Title = "Due To",
                    Typ = FieldTyp.Date,
                    Formatierung = TextFormat.Datum,
                    Column = "DueTo",
                    Description = "Legt den Termin der erwarteten oder notwendigen Fertigstellung fest",
                    CSS = " col-12 col-md-4 col-lg-4 ",
                    OnDisplay = new FieldDisplay(true, true, true, true),
                    OnDevice = DeviceDisplay.Desktop
                });

            }

            //if (view == "Priorization")
            //{
            //    // Performance
            //    Fields.Add(new Field() { Title = "Performance", Typ = FieldTyp.HR });
            //    Fields.AddRange(Field.DefaultFields(DefaultFieldTypes.Performance));
            //}
            if (view == "" || view == string.Empty || view == "Init")
            {
                // Default 
                Fields.Add(new Field()
                {
                    Title = "Aufgabe",
                    Description = "Beschreibt die inhaltliche Aufgabe.",
                    Typ = FieldTyp.Markdown,
                    IsDescription = true,
                    Column = "Description",
                    CSS = " col-12 col-md-12 col-lg-12 ",
                    OnDevice = DeviceDisplay.Desktop,
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });
                Fields.Add(new Field()
                {
                    Title = "Ergebnis",
                    Description = "Beschreibt das erwartete Ergebnis.",
                    Typ = FieldTyp.TextArea,
                    Column = "Result",
                    CSS = " col-12 col-md-12 col-lg-12 ",
                    OnDevice = DeviceDisplay.Desktop,
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });


                Fields.Add(new Field() { Title = "Assignment", Typ = FieldTyp.HR });
                Fields.Add(new Field()
                {
                    Title = "Owner",
                    Description = "Legt den Eigentümer der Aufgabe fest.",
                    Typ = FieldTyp.Select,
                    Association = AssociationTyp.Parents,
                    ItemType = "User",
                    Column = "Owner",
                    CSS = " col-12 col-md-4 col-lg-4 ",
                    OnDisplay = new FieldDisplay(true, true, true, false),

                });

                Fields.Add(new Field()
                {
                    Title = "Assign To",
                    Typ = FieldTyp.Select,
                    Association = AssociationTyp.Related,
                    ItemType = "User",
                    Column = "AssignTo",
                    Description = "Legt die fachliche und operative Verantwortung fest",
                    CSS = " col-12 col-md-4 col-lg-4 "
                });

                Fields.Add(new Field()
                {
                    Title = "Due To",
                    Typ = FieldTyp.Date,
                    Formatierung = TextFormat.Datum,
                    Column = "DueTo",
                    Description = "Legt den Termin der erwarteten oder notwendigen Fertigstellung fest",
                    CSS = " col-12 col-md-4 col-lg-4 ",
                    OnDisplay = new FieldDisplay(true, true, true, true),
                    OnDevice = DeviceDisplay.Desktop
                });



                // Performance
                //Fields.Add(new Field() { Title = "Performance", Typ = FieldTyp.HR });
                //Fields.AddRange(Field.DefaultFields(DefaultFieldTypes.Performance));

                // Estimation 
                Fields.Add(new Field() { Title = "Estimation", Typ = FieldTyp.HR });
                Fields.Add(new Field()
                {
                    Title = "Aufwand (h)",
                    Typ = FieldTyp.Integer,
                    Column = "Effort",
                    Extension = "h",
                    Description = "Geschätzter Aufwand in Arbeitsstunden",
                    CSS = " col-12 col-md-4 col-lg-4 ",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });

                Fields.Add(new Field()
                {
                    Title = "Budget",
                    Typ = FieldTyp.Money,
                    Column = "Budget",
                    Description = "Benötigtes Budget in EUR",
                    CSS = " col-12 col-md-4 col-lg-4 ",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });

                Fields.Add(new Field()
                {
                    Title = "Aktiv",
                    Typ = FieldTyp.CheckBox,
                    Column = "IsActive",
                    DefaultValue = "true",
                    TrueText = "Aktiv",
                    FalseText = "Inaktiv",
                    CSS = " col-12 col-md-4 col-lg-4 ",
                    OnDisplay = new FieldDisplay(true, true, false, false),
                });
            }

            return Fields;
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
