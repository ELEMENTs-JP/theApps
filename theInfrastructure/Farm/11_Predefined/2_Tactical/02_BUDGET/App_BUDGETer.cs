using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    // App 
    public class App_BUDGETer : BaseApp, IApp
    {
        public App_BUDGETer()
        { 
            Name = "BUDGETer";
            Title = "the BUDGETer";
            Group = "Tactic";
            IsActive = true;
            IsNavigation = true;
            Typ = AppTyp.Predefined;
            this.HasReporting = false;
            Sortierung = 3;
        }

        public override async Task<List<IDTO>> GetProcesses(AssociationTyp ast = AssociationTyp.Association)
        {
            List<IDTO> Boards = new();

            Boards.Add(Helper.GetProcessPage("Cost"));

            return Boards;
        }

        public override async Task<List<IDTO>> GetBoards(AssociationTyp ast = AssociationTyp.Association)
        {
            List<IDTO> Boards = new();

            //Boards.Add(new DTO() {
            //    GUID = new Guid("A07B06F7-B74E-4DD7-9CE8-4043BCA0CCD7"),
            //    MasterGUID = Guid.Empty,
            //    Title = "Priorization Board",
            //    ["Description"] = "Board zur Priorisierung von Produkten",
            //    ["IsActive"] = "true",
            //    ["Typ"] = "Priorization",
            //    ["ItemType"] = "Product",
            //});

            return Boards;
        }

        public override async Task<List<IItemType>> GetItemTypes(AssociationTyp typ = AssociationTyp.Association)
        {
            List<IItemType> ItemTypes = new();

            // ItemTypes 
            ItemTypes.Add(new ItemType_Budget(BudgetLevel.GlobalBudget));
            ItemTypes.Add(new ItemType_Budget(BudgetLevel.FixedBudget));
            ItemTypes.Add(new ItemType_Budget(BudgetLevel.VirtualBudget));
            ItemTypes.Add(new ItemType_FinanceRelevantFile());
            ItemTypes.Add(new ItemType_Cost());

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
