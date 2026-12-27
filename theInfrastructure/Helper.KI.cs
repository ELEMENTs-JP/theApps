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

            // the Business MODELer
            if (ItemType == "BusinessModel")
            {
                // KI Liste 
                config.ListConfig.IsListGeneratorActive = true;
                config.ListConfig.Title = "Geschäftsmodelle erstellen";
                config.ListConfig.Kontext = "Das Unternehmen wird in Deutschland gegründet";
                config.ListConfig.Role = "IHK Berater, Unternehmensberater";
                config.ListConfig.Aufgabe = "Erstelle eine Liste vielfältiger, eigenständiger Geschäftsmodelle auf Basis des Inputs des Nutzers auf Deutsch";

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

            // the WORKer 
            if (ItemType == "Project")
            {   
                // KI Liste 
                config.ListConfig.IsListGeneratorActive = true;
                // config.ListConfig.Title = "Geschäftsmodelle erstellen";
                // config.ListConfig.Kontext = "Das Unternehmen wird in Deutschland gegründet";
                config.ListConfig.Role = "Projektleiter";
                config.ListConfig.Aufgabe = "Erstelle eine Liste von Projekten gem. der Eingabe des Nutzers auf Deutsch";

                // Ki Entwicklung 
                config.DeveloperConfig.IsItemDeveloperActive = true;
                config.DeveloperConfig.ToCreateAndAssignItemType = "Milestone";
                config.DeveloperConfig.Title = "Projekt mit Meilensteinen entwickeln";
                config.DeveloperConfig.Description = "Erstellt eine Liste von Meilensteinen basierend auf der Projektdefinition.";
                config.DeveloperConfig.Input = "Erstelle eine Liste von Meilensteinen basierend auf der Projektdefinition.";
                config.DeveloperConfig.Aufgabe = "Erstelle eine Liste von Meilensteinen basierend auf der Projektdefinition und dem Input des Nutzers.";

                // KI Q&A 
                config.QAConfig.IsItemQAActive = true;
                config.QAConfig.Input = "Was ist für dieses Projekt notwendig? Wie sehen die Voraussetzungen aus? Wie könnten mögliche Lösungen aussehen?";

            }

      

            return config;
        }

    }
}
