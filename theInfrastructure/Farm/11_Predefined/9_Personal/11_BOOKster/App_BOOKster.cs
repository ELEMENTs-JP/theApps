using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    // App 
    public class App_BOOKster : BaseApp, IApp
    {
        public App_BOOKster()
        { 
            Name = "BOOKster";
            Title = "the BOOKster";
            Group = "Personal";
            IsActive = true;
            IsNavigation = true;
            Typ = AppTyp.Predefined;
            this.HasReporting = false;
            Sortierung = 9;
        }

        public override async Task<List<IItemType>> GetItemTypes(AssociationTyp typ = AssociationTyp.Association)
        {
            List<IItemType> ItemTypes = new();

            // ItemTypes 
            ItemTypes.Add(new ItemType_Book());
            ItemTypes.Add(new ItemType_Storyline());
            ItemTypes.Add(new ItemType_Chapter());
            ItemTypes.Add(new ItemType_Passage());

            return ItemTypes;
        }

        public override async Task<List<IDTO>> GetBoards(AssociationTyp ast = AssociationTyp.Association)
        {
            List<IDTO> Boards = new();

            Boards.Add(new DTO()
            {
                GUID = new Guid("673EF4E4-3AFA-400D-93E6-7A49AFD3CC3E"),
                MasterGUID = Guid.Empty,
                Title = "Buchansicht",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "BookView",
                ["ItemType"] = "Chapter", // Items 
                ["ParentItemType"] = "Book", // Related 
                ["CSS"] = " container ", // Related 
            });

            Boards.Add(new DTO()
            {
                GUID = new Guid("157DC7C4-10F2-4BD4-92A6-DDD9663E823E"),
                MasterGUID = Guid.Empty,
                Title = "Handlungsbogen",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "Handlungsbogen",
                ["ItemType"] = "Chapter", // Items 
                ["ParentItemType"] = "Book", // Related 
            });

            Boards.Add(new DTO()
            {
                GUID = new Guid("E2A42390-C89C-40B5-8E4F-7EBB01DDA450"),
                MasterGUID = Guid.Empty,
                Title = "Dramaturgie",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "Book",
                ["ItemType"] = "Chapter", // Items 
                ["ParentItemType"] = "Book", // Related 
            });

            return Boards;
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

            //comps.Add(new ComponentDefinition
            //{
            //    Namespace = "theControls",
            //    ClassName = "OkrByPriority",
            //    Name = "OKR List",
            //    CSS = " col-12 col-xl-4 p-2",
            //    Group = "OKR"
            //});

            //comps.Add(new ComponentDefinition
            //{
            //    Namespace = "theControls",
            //    ClassName = "OkrByStatus",
            //    Name = "OKR List",
            //    CSS = " col-12 col-xl-4 p-2",
            //    Group = "OKR"
            //});

            return comps;
        }
    }
}
