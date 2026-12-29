using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace theInfrastructure
{
    public static partial class Helper
    {
        public static IDTO GetProcessPage(string typ = "...")
        {
            List<IDTO> processPageDefinition = new();


            processPageDefinition.Add(new DTO()
            {
                GUID = new Guid("614F78BE-8EBB-44A7-ACD1-0A2712E65AFF"),
                MasterGUID = Guid.Empty,
                Title = "Kostenerfassung",
                ["Description"] = "Geschäftsprozess zur Erfassung und Zuordnung von Kosten",
                ["IsActive"] = "true",
                ["Typ"] = "Cost",
                ["ItemType"] = "Product",
            });


            //// Template 
            //processPageDefinition.Add(new DTO()
            //{
            //    GUID = new Guid("..."),
            //    MasterGUID = Guid.Empty,
            //    Title = "Template",
            //    ["Description"] = "",
            //    ["IsActive"] = "true",
            //    ["Typ"] = "Template",
            //    ["ItemType"] = "Element",
            //    ["ParentItemType"] = "BusinessModel",
            //});

            IDTO? item = processPageDefinition.Find(se => se["Typ"] == typ);
            return item;
        }
        public static IDTO? GetBoardConfigItem(string typ = "", string id = "")
        {
            List<IDTO> Boards = new();


            // Business Model 
            Boards.Add(new DTO()
            {
                GUID = new Guid("272E7718-CCD0-44B7-A9A9-57B5D00F2FC7"),
                MasterGUID = Guid.Empty,
                Title = "Business Model Canvas",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "BMC",
                ["ItemType"] = "Element",
                ["ParentItemType"] = "BusinessModel",
                ["theID"] = ""
            });
            Boards.Add(new DTO()
            {
                GUID = new Guid("6790A729-3D00-425D-B0E3-D8472841B5F5"),
                MasterGUID = Guid.Empty,
                Title = "Business Model Priorization",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "BMCPRIO",
                ["ItemType"] = "BusinessModel",
                ["theID"] = ""
            });


            // Strategyzer 
            Boards.Add(new DTO()
            {
                GUID = new Guid("2182BA67-BA77-4FFA-98F2-4911F2666C19"),
                MasterGUID = Guid.Empty,
                Title = "Strategisches Geschäftsfeld",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "SGF",
                ["ItemType"] = "Dimension", // Items 
                ["ParentItemType"] = "SGF", // Items 
                ["theID"] = ""
            });
            Boards.Add(new DTO()
            {
                GUID = new Guid("F20A65AB-AA73-41A1-B338-2CF9A19B27F4"),
                MasterGUID = Guid.Empty,
                Title = "Ansoff Matrix",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "Ansoff",
                ["ItemType"] = "Strategy", // Items 
                ["theID"] = ""
            });


            Boards.Add(new DTO()
            {
                GUID = new Guid("778BC6DD-43EB-42A2-98BA-D7FF6871BA3E"),
                MasterGUID = Guid.Empty,
                Title = "Strategy Balanced Scorecard",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "BSC",
                ["ItemType"] = "KPI",
                ["ParentItemType"] = "Strategy",
                ["theID"] = ""
            });

            Boards.Add(new DTO()
            {
                GUID = new Guid("F818A466-C675-45A8-B107-4E99D53EAD88"),
                MasterGUID = Guid.Empty,
                Title = "PESTEL Analysis",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "PESTEL",
                ["ItemType"] = "PESTEL",
                ["ParentItemType"] = "Strategy",
                ["theID"] = ""
            });

            Boards.Add(new DTO()
            {
                GUID = new Guid("7EBE3318-8207-4E3C-AB22-D4EAD70C2C8F"),
                MasterGUID = Guid.Empty,
                Title = "SWOT Analysis",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "SWOT",
                ["ItemType"] = "SWOT",
                ["ParentItemType"] = "Strategy",
                ["theID"] = ""
            });

            // Business DEVELOPer 
            Boards.Add(new DTO()
            {
                GUID = new Guid("D1CE0701-8E13-4003-8EEE-2030462EA74C"),
                MasterGUID = Guid.Empty,
                Title = "Business Case Priorisierung",
                ["Description"] = "Board zur Priorisierung von Business Cases",
                ["IsActive"] = "true",
                ["Typ"] = "Moscow",
                ["ItemType"] = "BusinessCase",
                ["theID"] = ""
            });

            // RISK 
            Boards.Add(new DTO()
            {
                GUID = new Guid("3F7180BE-BBEE-488F-85A0-7401F2E6D9E6"),
                MasterGUID = Guid.Empty,
                Title = "Scenario Risiken",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "RISK",
                ["ItemType"] = "Risiko",
                ["ParentItemType"] = "Scenario",
                ["theID"] = ""

            });

            Boards.Add(new DTO()
            {
                GUID = new Guid("380EABC2-3F9D-4D7D-82CA-91AEDD4AA26F\r\n"),
                MasterGUID = Guid.Empty,
                Title = "Assessment",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "RiskAssessment",
                ["ItemType"] = "Risiko",
                ["ParentItemType"] = "Scenario",
                ["theID"] = ""
            });



            // Product 
            Boards.Add(new DTO()
            {
                GUID = new Guid("A07B06F7-B74E-4DD7-9CE8-4043BCA0CCD7"),
                MasterGUID = Guid.Empty,
                Title = "Product Priorization",
                ["Description"] = "Priorisierung von Produkten",
                ["IsActive"] = "true",
                ["Typ"] = "Priorization",
                ["ItemType"] = "Product",
                ["theID"] = "ProductPRIO",
                ["Mode"] = "List"
            });
            Boards.Add(new DTO()
            {
                GUID = new Guid("FC6CE6AC-C02C-40B9-BAD3-6B22D6FC1719"),
                MasterGUID = Guid.Empty,
                Title = "Feature Priorization",
                ["Description"] = "Priorisierung von Features",
                ["IsActive"] = "true",
                ["Typ"] = "Priorization",
                ["ItemType"] = "Feature",
                ["ParentItemType"] = "Product",
                ["theID"] = "FeaturePRIO",
                ["Mode"] = "Related"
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
                ["theID"] = "ProductBacklog"
            });


            IDTO? item = default;
            if (!string.IsNullOrEmpty(typ))
            { 
                item = Boards.Find(se => se["Typ"] == typ);
            }
            if (!string.IsNullOrEmpty(id))
            { 
                item = Boards.Find(se => se["theID"] == id);
            }
            return item;
        }

    }
}
