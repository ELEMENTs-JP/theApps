using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    // App 
    public class App_PRODUCT : BaseApp, IApp
    {
        public App_PRODUCT()
        { 
            Name = "PRODUCT";
            Title = "the PRODUCTler";
            Group = "Operation";
            IsActive = true;
            IsNavigation = true;
            Typ = AppTyp.Predefined;
            this.HasReporting = true;
            Sortierung = 3;
        }

        public override async Task<List<IDTO>> GetBoards(AssociationTyp ast = AssociationTyp.Association)
        {
            List<IDTO> Boards = new();

            Boards.Add(new DTO() {
                GUID = new Guid("A07B06F7-B74E-4DD7-9CE8-4043BCA0CCD7"),
                MasterGUID = Guid.Empty,
                Title = "Priorization",
                ["Description"] = "Priorisierung von Produkten",
                ["IsActive"] = "true",
                ["Typ"] = "Priorization",
                ["ItemType"] = "Product",
            });

            Boards.Add(new DTO()
            {
                GUID = new Guid("90C5DFE6-4262-4320-8F52-7FA6E4D13630"),
                MasterGUID = Guid.Empty,
                Title = "Backlog",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "Backlog",
                ["ItemType"] = "UserStory",
                ["ParentItemType"] = "Product",
            });

            Boards.Add(new DTO()
            {
                GUID = new Guid("A021A31D-C6FD-40F5-8949-73F594BA9504"),
                MasterGUID = Guid.Empty,
                Title = "Kanban",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "Kanban",
                ["ItemType"] = "UserStory",
            });

            return Boards;
        }

        public override async Task<List<IItemType>> GetItemTypes(AssociationTyp typ = AssociationTyp.Association)
        {
            List<IItemType> ItemTypes = new();

            // ItemTypes 
            ItemTypes.Add(new ItemType_Product());
            ItemTypes.Add(new ItemType_Feature());

            ItemTypes.Add(new ItemType_Story(StoryTyp.Epic));
            ItemTypes.Add(new ItemType_Story(StoryTyp.UserStory));
            ItemTypes.Add(new ItemType_Story(StoryTyp.Bug));

            ItemTypes.Add(new ItemType_ProductOutput(ItemType_ProductOutput.ProductOutputTyp.Release));
            ItemTypes.Add(new ItemType_ProductOutput(ItemType_ProductOutput.ProductOutputTyp.Version));
            ItemTypes.Add(new ItemType_ProductOutput(ItemType_ProductOutput.ProductOutputTyp.Edition));

            ItemTypes.Add(new ItemType_ProductInput(ItemType_ProductInput.ProductInputTyp.FocusGroup));
            ItemTypes.Add(new ItemType_ProductInput(ItemType_ProductInput.ProductInputTyp.Idea));
            ItemTypes.Add(new ItemType_ProductInput(ItemType_ProductInput.ProductInputTyp.Requirement));
            ItemTypes.Add(new ItemType_ProductInput(ItemType_ProductInput.ProductInputTyp.Persona));
            ItemTypes.Add(new ItemType_ProductInput(ItemType_ProductInput.ProductInputTyp.JobToBeDone));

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
