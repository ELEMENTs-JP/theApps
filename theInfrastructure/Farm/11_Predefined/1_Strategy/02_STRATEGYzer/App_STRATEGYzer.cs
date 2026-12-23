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

            Boards.Add(Helper.GetBoardConfigItem("Ansoff"));
            Boards.Add(Helper.GetBoardConfigItem("SGF"));
            //Boards.Add(Helper.GetBoardConfigItem("BSC"));
            //Boards.Add(Helper.GetBoardConfigItem("PESTEL"));
            //Boards.Add(Helper.GetBoardConfigItem("SWOT"));

            return Boards;
        }

        public override async Task<List<IItemType>> GetItemTypes(AssociationTyp typ = AssociationTyp.Association)
        {
            List<IItemType> ItemTypes = new();

            // ItemTypes 
            ItemTypes.Add(new ItemType_SGF());
            ItemTypes.Add(new ItemType_Dimension());

            ItemTypes.Add(new ItemType_Strategy());
            ItemTypes.Add(new ItemType_Initiative());
            ItemTypes.Add(new ItemType_KPI());
            ItemTypes.Add(new ItemType_SWOT());
            ItemTypes.Add(new ItemType_PESTEL());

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
