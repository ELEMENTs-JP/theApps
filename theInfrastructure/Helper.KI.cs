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

            // the STRATEGYzer 
            if (ItemType == "SGF")
            {
                // Liste 
                config.ListConfig.IsListGeneratorActive = true;
                config.ListConfig.Title = "Strategische Geschäftsfelder erarbeiten";
                config.ListConfig.Input = "Erstelle vielfältige Strategische Geschäftsfelder.";
                config.ListConfig.Kontext = "";
                config.ListConfig.Kontext_Placeholder = "Formulieren Sie Eigenschaften wie Unternehmensgröße: ..., Zielgruppe: ..., Branche: ..., Standort: ..., eigene Ressourcen: ... (z.B. Anzahl an Mitarbeiter), etc.";
                config.ListConfig.Role = "IHK Berater, Unternehmensberater";
                config.ListConfig.Aufgabe = "Erstelle eine Liste vielfältiger, eigenständiger Strategische Geschäftsfelder auf Basis des Inputs des Nutzers auf Deutsch";

                // Optimierung 
                config.OptimizerConfig.IsItemOptimizerActive = true;
                config.OptimizerConfig.Rolle = "Unternehmensberater";
                config.OptimizerConfig.Input = "Analysiere das bestehende Strategische Geschäftsfeld und optimiere es auf Basis der Eingabe.";
                config.OptimizerConfig.Kontext_Placeholder = "Formulieren sie Eigenschaften mit denen das Geschäftsfeld verbessert bzw. spezifiziert werden kann.";
            }
            if (ItemType == "Strategy")
            {
                // Liste 
                config.ListConfig.IsListGeneratorActive = true;
                config.ListConfig.Title = "Strategien erarbeiten";
                config.ListConfig.Input = "Erstelle vielfältige Strategien.";
                config.ListConfig.Kontext = "";
                config.ListConfig.Kontext_Placeholder = "Formulieren Sie Eigenschaften wie Profil des Unternehmens: ..., Branche: ..., Zielgruppe: ..., Zielsetzung: ..., Restriktionen: ... (z.B. Anzahl an Mitarbeiter), Zeithorizont: ..., gewünschtes Framework: ... (z.B. Ansoff, McKinsey, etc.)";
                config.ListConfig.Role = "IHK Berater, Unternehmensberater";
                config.ListConfig.Aufgabe = "Erstelle eine Liste vielfältiger, eigenständiger Strategien auf Basis des Inputs des Nutzer und des Kontextes sauf Deutsch";

                // Optimierung 
                config.OptimizerConfig.IsItemOptimizerActive = true;
                config.OptimizerConfig.Rolle = "Unternehmensberater";
                config.OptimizerConfig.Input = "Analysiere die bestehende Strategie und optimiere diese.";
                config.OptimizerConfig.Kontext = "";
                config.OptimizerConfig.Kontext_Placeholder = "Formulieren sie Eigenschaften mit denen das Geschäftsfeld verbessert bzw. spezifiziert werden kann.";
            }

            // the PRODUCTler
            if (ItemType == "Product")
            {
                // Liste 
                config.ListConfig.IsListGeneratorActive = true;
                config.ListConfig.Title = "Produkte erarbeiten";
                config.ListConfig.Input = "Erstelle Produkte in Bezug auf den Kontext.";
                config.ListConfig.Kontext = "";
                config.ListConfig.Kontext_Placeholder = "Formulieren Sie Eigenschaften der Produkte wie Technologie: ..., Branche: ..., Zielgruppe: ..., etc.";
                config.ListConfig.Role = "IHK Berater, Unternehmensberater";
                config.ListConfig.Aufgabe = "Erstelle eine Liste vielfältiger, eigenständiger Produkte auf Basis des Inputs des Nutzer und des Kontextes auf Deutsch";

                // Optimierung 
                config.OptimizerConfig.IsItemOptimizerActive = true;
                config.OptimizerConfig.Rolle = "Produktmanager, Produktspezialist";
                config.OptimizerConfig.Input = "";
                config.OptimizerConfig.Kontext = "";
                config.OptimizerConfig.Kontext_Placeholder = "Formulieren sie Aspekte die am Produkt verbessert werden müssen.";
                config.OptimizerConfig.Aufgabe = "Analysiere das Produkt indem du es in seine relevanten Bestandteile zerlegst, am Markt verbesserte Eigenschaften recherchierst und die Definition des Produktes unter Berücksichtigung des Input des Nutzers und des Kontext neu zusammensetzt und angemessen formulierst.";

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
