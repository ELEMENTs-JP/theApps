using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace theInfrastructure
{
    public class ItemType_Issue : BaseItemType, IItemType
    {
        public ItemType_Issue()
        {
            Name = "Issue";
            Title = "Issue";
            this.InSubNavigation = false;
            this.Order = 1;
            Description = "";
            this.IsPathElement = true;
            this.AppItemType = true;
            this.HtmlIcon = "";

            // Related ItemTypes for Search 
            // RelatedItemTypes = new() { new() { ItemType = "Feature" }, new() { ItemType = "Epic" } };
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
                    Column = "Inhalt",
                    Title = "Sachverhalt",
                    Typ = FieldTyp.Markdown,
                    CSS = "col-12",
                    IsDescription = true,
                    Description = "Beschreibung des Sachverhalts",
                    OnDisplay = new() { Add = true, Edit = true, Table = false, Related = false },
                });



                fields.Add(new Field()
                {
                    Column = "Typ",
                    Title = "Typ",
                    Typ = FieldTyp.DropDown,
                    CSS = "col-12 col-lg-4",
                    Description = "Typ des Issue?",
                    DefaultValue = "Event",
                    OnDisplay = new() { Add = false, Edit = true, Table = true, Related = false },
                    Items = new List<string>() {
                        "Event",  "Incident",
                        "Service Request",
                        "Problem", "Known Error",
                        "Workaround",  "Change",
                    },
                });

                fields.Add(new Field()
                {
                    Column = "Phase",
                    Title = "Phase",
                    Typ = FieldTyp.TextBlock,
                    CSS = "col-12 col-lg-4",
                    Description = "Phase des Issue",
                    DefaultValue = "Incomming",
                    OnDisplay = new() { Add = false, Edit = true, Table = true, Related = false },
                    Items = new List<string>() {
                        "in Analyse",  "in Bearbeitung",
                        "blockiert / wartend",
                        "Testen / Review",
                        "abgeschlossen",
                    },
                });


                fields.Add(new Field()
                {
                    Column = "Owner",
                    Title = "Owner",
                    Typ = FieldTyp.Select,
                    ItemType = "User",
                    CSS = "col-12 col-lg-4",
                    Description = "Wer ist der Owner?",
                });


                fields.Add(new Field()
                {
                    Column = "-z-",
                    Title = "Terminierung",
                    Typ = FieldTyp.HR,
                    OnDisplay = new() { Add = false, Edit = true, Table = true, Related = false },
                    CSS = "col-12"
                });

                fields.Add(new Field()
                {
                    Column = "Start",
                    Title = "Aufnahme",
                    Typ = FieldTyp.Date,
                    CSS = "col-12 col-lg-6",
                    Description = "",
                    OnDisplay = new() { Add = false, Edit = true, Table = true, Related = false },
                });
                fields.Add(new Field()
                {
                    Column = "Ende",
                    Title = "Abschluss",
                    Typ = FieldTyp.Date,
                    CSS = "col-12 col-lg-6",
                    Description = "",
                    OnDisplay = new() { Add = false, Edit = true, Table = true, Related = false },
                });




            }



            return fields;
        }

        public override async Task<IDTO> OnCreateItem(IItemEventArgs args)
        {
            await base.OnCreateItem(args);

            string startDate = await GetRelevantPropertyName(RelevantPropertyType.StartDate);
            if (!string.IsNullOrEmpty(startDate))
            {
                // set Year 
                args.Item[startDate] = DateTime.Now.Date.ToDateField();

                // Update 
                await args.SqlService.Update(args.Item);
            }

            string endDate = await GetRelevantPropertyName(RelevantPropertyType.EndDate);
            if (!string.IsNullOrEmpty(endDate))
            {
                // set Year 
                args.Item[endDate] = "";

                // Update 
                await args.SqlService.Update(args.Item);
            }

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
