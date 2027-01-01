using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    // App 
    public class App_PEOPLE : BaseApp, IApp
    {
        public App_PEOPLE()
        { 
            Name = "PEOPLE";
            Title = "the PEOPLEs";
            Group = "Cross";
            IsActive = true;
            IsNavigation = true;
            Typ = AppTyp.Predefined;
            Sortierung = 3;
        }

        public override async Task<List<IItemType>> GetItemTypes(AssociationTyp typ = AssociationTyp.Association)
        {
            List<IItemType> ItemTypes = new();

            // ItemTypes 
            ItemTypes.Add(new ItemType_Level(HRLevel.Unternehmen));
            ItemTypes.Add(new ItemType_Level(HRLevel.Abteilung));
            ItemTypes.Add(new ItemType_Level(HRLevel.Team));
            ItemTypes.Add(new ItemType_Employee());
            ItemTypes.Add(new ItemType_ConfidencialFile());

            return ItemTypes;
        }

        public override async Task<List<ComponentDefinition>> GetAppComponents(string typ = "")
        {
            List<ComponentDefinition> comps = new List<ComponentDefinition>();

            // Dashboard 
            //comps.Add(new ComponentDefinition
            //{
            //    Namespace = "theControls",
            //    ClassName = "Dashboard_OKR",
            //    Name = "OKR List",
            //    CSS = " col-12 my-2",
            //    Group = "OKR"
            //});


            return comps;
        }
    }
}
