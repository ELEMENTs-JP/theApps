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

        public override async Task<List<IItemType>> GetItemTypes(AssociationTyp typ = AssociationTyp.Association)
        {
            List<IItemType> ItemTypes = new();

            // ItemTypes 
            ItemTypes.Add(new ItemType_Product());
            ItemTypes.Add(new ItemType_Feature());

            ItemTypes.Add(new ItemType_Story(StoryTyp.Epic));
            ItemTypes.Add(new ItemType_Story(StoryTyp.UserStory));
            ItemTypes.Add(new ItemType_Story(StoryTyp.Bug));

            ItemTypes.Add(new ItemType_Output(ItemType_Output.ProductOutputTyp.Release));
            ItemTypes.Add(new ItemType_Output(ItemType_Output.ProductOutputTyp.Version));
            ItemTypes.Add(new ItemType_Output(ItemType_Output.ProductOutputTyp.Edition));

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
