using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    // App 
    public class App_MARKETING : BaseApp, IApp
    {
        public App_MARKETING()
        { 
            Name = "MARKETING";
            Title = "the MARKETING";
            Group = "Operation";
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
                GUID = new Guid("5D279160-F20D-4F1A-9131-7823682E541E"),
                MasterGUID = Guid.Empty,
                Title = "Brand Management",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "Brand",
                ["ItemType"] = "Brand",
            });

            return Boards;
        }

        public override async Task<List<IItemType>> GetItemTypes(AssociationTyp typ = AssociationTyp.Association)
        {
            List<IItemType> ItemTypes = new();

            // ItemTypes 
            ItemTypes.Add(new ItemType_Brand());
            ItemTypes.Add(new ItemType_Campagin());
            ItemTypes.Add(new ItemType_TargetGroup());
            ItemTypes.Add(new ItemType_Wettbewerber());
            ItemTypes.Add(new ItemType_Alternative());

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
