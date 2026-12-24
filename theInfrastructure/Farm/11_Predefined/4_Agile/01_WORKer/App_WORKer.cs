using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    // App 
    public class App_WORKER : BaseApp, IApp
    {
        public App_WORKER()
        { 
            Name = "WORKER";
            Title = "the WORKer";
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


            Boards.Add(new DTO()
            {
                GUID = new Guid("49FA2110-3245-4884-8367-2E11FFDDBDC9"),
                MasterGUID = Guid.Empty,
                Title = "Change",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "Change",
                ["ItemType"] = "Task",
                ["ParentItemType"] = "Project",
            });


            Boards.Add(new DTO()
            {
                GUID = new Guid("A021A31D-C6FD-40F5-8949-73F594BA9504"),
                MasterGUID = Guid.Empty,
                Title = "Kanban",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "Kanban",
                ["ItemType"] = "Task",
                ["ParentItemType"] = "Project",
            });

            return Boards;
        }

        public override async Task<List<IItemType>> GetItemTypes(AssociationTyp typ = AssociationTyp.Association)
        {
            List<IItemType> ItemTypes = new();

            // ItemTypes 
            ItemTypes.Add(new ItemType_Project());
            ItemTypes.Add(new ItemType_Deliverable());
            ItemTypes.Add(new ItemType_Milestone());
            ItemTypes.Add(new ItemType_Phase());
            ItemTypes.Add(new ItemType_Package());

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
