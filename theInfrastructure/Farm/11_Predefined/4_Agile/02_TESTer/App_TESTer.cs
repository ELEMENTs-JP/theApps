using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    // App 
    public class App_TESTer : BaseApp, IApp
    {
        public App_TESTer()
        { 
            Name = "TESTer";
            Title = "the TESTer";
            Group = "Agile";
            IsActive = true;
            IsNavigation = true;
            Typ = AppTyp.Predefined;
            this.HasReporting = false;
            Sortierung = 3;
        }

        public override async Task<List<IDTO>> GetBoards(AssociationTyp ast = AssociationTyp.Association)
        {
            List<IDTO> Boards = new();

            //Boards.Add(new DTO()
            //{
            //    GUID = new Guid("3762020B-105B-47B6-8EB0-D72D431A73E5"),
            //    MasterGUID = Guid.Empty,
            //    Title = "Kanban",
            //    ["Description"] = "",
            //    ["IsActive"] = "true",
            //    ["Typ"] = "Kanban",
            //    ["ItemType"] = "Task",
            //    ["ParentItemType"] = "Project",
            //});

            return Boards;
        }

        public override async Task<List<IItemType>> GetItemTypes(AssociationTyp typ = AssociationTyp.Association)
        {
            List<IItemType> ItemTypes = new();

            // ItemTypes 
            ItemTypes.Add(new ItemType_TestConcept());

            ItemTypes.Add(new ItemType_TestEnvironment());
            ItemTypes.Add(new ItemType_TestData());
            
            ItemTypes.Add(new ItemType_TestCase());
            ItemTypes.Add(new ItemType_TestRun());
            ItemTypes.Add(new ItemType_TestStep());
            ItemTypes.Add(new ItemType_TestResult());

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
