using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    // App 
    public class App_BusinessMODELer : BaseApp, IApp
    {
        public App_BusinessMODELer()
        {
            Name = "BusinessMODELer";
            Title = "the Business MODELer";
            Group = "Strategy";
            IsActive = true;
            IsNavigation = true;
            Typ = AppTyp.Predefined;
            this.HasReporting = false;
            Sortierung = 1;
        }

        public override IDTO ConfigItem(string typ = "Board")
        {
            if (typ == "Board")
            {
                return new DTO()
                {
                    GUID = new Guid("272E7718-CCD0-44B7-A9A9-57B5D00F2FC7"),
                    MasterGUID = Guid.Empty,
                    Title = "Business Model Canvas",
                    ["Description"] = "",
                    ["IsActive"] = "true",
                    ["Typ"] = "BMC",
                    ["ItemType"] = "Element",
                    ["ParentItemType"] = "BusinessModel",
                };
            }

            return null;
        }
        public override async Task<List<IDTO>> GetBoards(AssociationTyp ast = AssociationTyp.Association)
        {
            List<IDTO> Boards = new();

            Boards.Add(ConfigItem("Board"));

            return Boards;
        }

        public override async Task<List<IItemType>> GetItemTypes(AssociationTyp typ = AssociationTyp.Association)
        {
            List<IItemType> ItemTypes = new();

            // ItemTypes 
            ItemTypes.Add(new ItemType_BusinessModel());
            ItemTypes.Add(new ItemType_Element());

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
