using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    // App 
    public class App_STRATEGYzer : BaseApp, IApp
    {
        public App_STRATEGYzer()
        { 
            Name = "STRATEGYzer";
            Title = "the STRATEGYzer";
            Group = "Strategy";
            IsActive = true;
            IsNavigation = true;
            Typ = AppTyp.Predefined;
            this.HasReporting = false;
            Sortierung = 3;
        }

        public override async Task<List<IDTO>> GetBoards(AssociationTyp ast = AssociationTyp.Association)
        {
            List<IDTO> Boards = new();

            Boards.Add(new DTO()
            {
                GUID = new Guid("F20A65AB-AA73-41A1-B338-2CF9A19B27F4"),
                MasterGUID = Guid.Empty,
                Title = "Ansoff Matrix",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "Ansoff",
                ["ItemType"] = "Strategy",
            });

            Boards.Add(new DTO()
            {
                GUID = new Guid("778BC6DD-43EB-42A2-98BA-D7FF6871BA3E\r\n"),
                MasterGUID = Guid.Empty,
                Title = "Balanced Scorecard",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "BSC",
                ["ItemType"] = "Perspective",
                ["ParentItemType"] = "Strategy",
            });

            return Boards;
        }

        public override async Task<List<IItemType>> GetItemTypes(AssociationTyp typ = AssociationTyp.Association)
        {
            List<IItemType> ItemTypes = new();

            // ItemTypes 
            ItemTypes.Add(new ItemType_Strategy());
            ItemTypes.Add(new ItemType_Perspective());

            return ItemTypes;
        }

        public override async Task<List<ComponentDefinition>> GetAppComponents(string typ = "")
        {
            List<ComponentDefinition> comps = new List<ComponentDefinition>();

            // Dashboard 
            //comps.Add(new ComponentDefinition
            //{
            //    Namespace = "theControls",
            //    ClassName = "OkrExplorer",
            //    Name = "OKR List",
            //    CSS = " col-12 my-2",
            //    Group = "OKR"
            //});


            return comps;
        }
        public override async Task<List<ComponentDefinition>> GetReportComponents(string typ = "")
        {
            List<ComponentDefinition> comps = new List<ComponentDefinition>();

            // Dashboard 
            //comps.Add(new ComponentDefinition
            //{
            //    Namespace = "theControls",
            //    ClassName = "OkrOverallProgress",
            //    Name = "OKR List",
            //    CSS = " col-12 col-xl-4 p-2",
            //    Group = "OKR"
            //});


            return comps;
        }
    }
}
