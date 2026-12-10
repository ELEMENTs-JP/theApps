using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    // App 
    public class App_OKR : BaseApp, IApp
    {
        public App_OKR()
        { 
            Name = "OKR";
            Title = "the OKRler";
            Group = "Strategy";
            IsActive = true;
            IsNavigation = true;
            Typ = AppTyp.Predefined;
            this.HasReporting = true;
            Sortierung = 3;
        }

        public override async Task<List<IDTO>> GetBoards(AssociationTyp ast = AssociationTyp.Association)
        {
            List<IDTO> Boards = new();

            Boards.Add(
                new DTO()
                {
                    
                }
                );

            return Boards;
        }
        public override async Task<List<IItemType>> GetItemTypes(AssociationTyp typ = AssociationTyp.Association)
        {
            List<IItemType> ItemTypes = new();

            // ItemTypes 
            ItemTypes.Add(new ItemType_Objective());
            ItemTypes.Add(new ItemType_KeyResult());
            ItemTypes.Add(new ItemType_Alignment());
            ItemTypes.Add(new ItemType_CheckIn());

            return ItemTypes;
        }

        public override async Task<List<ComponentDefinition>> GetAppComponents(string typ = "")
        {
            List<ComponentDefinition> comps = new List<ComponentDefinition>();

            // Dashboard 
            comps.Add(new ComponentDefinition
            {
                Namespace = "theControls",
                ClassName = "OkrExplorer",
                Name = "OKR List",
                CSS = " col-12 my-2",
                Group = "OKR"
            });


            return comps;
        }
        public override async Task<List<ComponentDefinition>> GetReportComponents(string typ = "")
        {
            List<ComponentDefinition> comps = new List<ComponentDefinition>();

            // Dashboard 
            comps.Add(new ComponentDefinition
            {
                Namespace = "theControls",
                ClassName = "OkrOverallProgress",
                Name = "OKR List",
                CSS = " col-12 col-xl-4 p-2",
                Group = "OKR"
            });

            comps.Add(new ComponentDefinition
            {
                Namespace = "theControls",
                ClassName = "OkrByPriority",
                Name = "OKR List",
                CSS = " col-12 col-xl-4 p-2",
                Group = "OKR"
            });

            comps.Add(new ComponentDefinition
            {
                Namespace = "theControls",
                ClassName = "OkrByStatus",
                Name = "OKR List",
                CSS = " col-12 col-xl-4 p-2",
                Group = "OKR"
            });

            // Dashboard 
            comps.Add(new ComponentDefinition
            {
                Namespace = "theControls",
                ClassName = "OkrByLevel",
                Name = "OKR List",
                CSS = " col-12 col-xl-4 p-2",
                Group = "OKR"
            });

            comps.Add(new ComponentDefinition
            {
                Namespace = "theControls",
                ClassName = "OkrCoverage",
                Name = "OKR List",
                CSS = " col-12 col-xl-4 p-2",
                Group = "OKR"
            });

            comps.Add(new ComponentDefinition
            {
                Namespace = "theControls",
                ClassName = "OkrStrategyCoverage",
                Name = "OKR List",
                CSS = " col-12 col-xl-4 p-2",
                Group = "OKR"
            });

            // Dashboard 
            comps.Add(new ComponentDefinition
            {
                Namespace = "theControls",
                ClassName = "TopFlopByProgress",
                Name = "OKR List",
                CSS = " col-12 col-xl-4 p-2",
                Group = "OKR",
                Parameters = new Dictionary<string, object>
                {
                    ["ItemType"] = "Objective",
                }
            });

            comps.Add(new ComponentDefinition
            {
                Namespace = "theControls",
                ClassName = "TopFlopByProgress",
                Name = "OKR List",
                CSS = " col-12 col-xl-4 p-2",
                Group = "OKR",
                Parameters = new Dictionary<string, object>
                {
                    ["ItemType"] = "KeyResult",
                }
            });

            comps.Add(new ComponentDefinition
            {
                Namespace = "theControls",
                ClassName = "NewestByDate",
                Name = "OKR List",
                CSS = " col-12 col-xl-4 p-2",
                Group = "OKR",
                Parameters = new Dictionary<string, object>
                {
                    ["ItemType"] = "CheckIn",
                }
            });

            return comps;
        }
    }
}
