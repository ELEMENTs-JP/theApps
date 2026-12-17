using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    // App 
    public class App_BusinessDEVELOPer : BaseApp, IApp
    {
        public App_BusinessDEVELOPer()
        { 
            Name = "BusinessDEVELOPer";
            Title = "the Business DEVELOPer";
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
                GUID = new Guid("D1CE0701-8E13-4003-8EEE-2030462EA74C"),
                MasterGUID = Guid.Empty,
                Title = "Business Case Priorisierung",
                ["Description"] = "Board zur Priorisierung von Business Cases",
                ["IsActive"] = "true",
                ["Typ"] = "Moscow",
                ["ItemType"] = "BusinessCase",
            });

            return Boards;
        }

        public override async Task<List<IItemType>> GetItemTypes(AssociationTyp typ = AssociationTyp.Association)
        {
            List<IItemType> ItemTypes = new();

            // ItemTypes 
            ItemTypes.Add(new ItemType_BusinessCase());
            ItemTypes.Add(new ItemType_Trend());
            ItemTypes.Add(new ItemType_Topic());
            ItemTypes.Add(new ItemType_Market());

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
