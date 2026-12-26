using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using theGeneration;

namespace theInfrastructure
{
    public static partial class Helper
    {

        public static KiConfiguration GetKiConfig(string ItemType)
        {
            KiConfiguration config = new();

            if (ItemType == "BusinessModel")
            {
                // KI Liste 
                config.ListConfig.IsListGeneratorActive = true;
                config.ListConfig.Title = "Geschäftsmodelle erstellen";
                config.ListConfig.Kontext = "Das Unternehmen wird in Deutschland gegründet";
                config.ListConfig.Role = "IHK Berater, Unternehmensberater";
                config.ListConfig.Aufgabe = "Erstelle eine flache Liste vielfältiger, eigenständiger Geschäftsmodelle auf Deutsch";

                // Ki Optimierung 
                config.OptimizerConfig.IsItemOptimizerActive = true;

                // Ki Entwicklung 
                config.DeveloperConfig.IsItemDeveloperActive = true;
                config.DeveloperConfig.ToCreateAndAssignItemType = "Element";
                config.DeveloperConfig.Title = "Geschäftsmodell weiter entwickeln";
                config.DeveloperConfig.Description = "Erstellt eine Reihe von Einträgen basierend auf den Strukturelementen des Business Model Canvas.";
                config.DeveloperConfig.Input = "Erstelle ein Geschäftsmodell auf Basis des Business Modell Canvas";

                // KI Q&A 
                config.QAConfig.IsItemQAActive = true;
                config.QAConfig.Input = "Was ist für dieses Geschäftsmodell notwendig?";
            }

            if (ItemType == "Element")
            {
                // Ki Optimierung 
                config.OptimizerConfig.IsItemOptimizerActive = true;

                // KI Q&A 
                config.QAConfig.IsItemQAActive = true;
                config.QAConfig.Input = "Was ist für diesen Teil des Geschäftsmodells notwendig? Wie sehen die Voraussetzungen aus? Wie könnten mögliche Lösungen aussehen?";
            }

            return config;
        }

    }
}
