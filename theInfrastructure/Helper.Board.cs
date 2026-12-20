using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace theInfrastructure
{
    public static partial class Helper
    {
        public static IDTO? GetBoardConfigItem(string typ = "BMC")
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
                });


            // Strategyzer 
            Boards.Add(new DTO()
            {
                GUID = new Guid("F20A65AB-AA73-41A1-B338-2CF9A19B27F4"),
                MasterGUID = Guid.Empty,
                Title = "Ansoff Matrix",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "Ansoff",
                ["ItemType"] = "Strategy", // Items 
            });

            Boards.Add(new DTO()
            {
                GUID = new Guid("778BC6DD-43EB-42A2-98BA-D7FF6871BA3E"),
                MasterGUID = Guid.Empty,
                Title = "Balanced Scorecard",
                ["Description"] = "",
                ["IsActive"] = "true",
                ["Typ"] = "BSC",
                ["ItemType"] = "BSC",
                ["ParentItemType"] = "Strategy",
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

            });

            IDTO? item = Boards.Find(se => se["Typ"] == typ);
            return item;
        }

    }
}
