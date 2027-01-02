using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json;
using theGeneration;

namespace theInfrastructure
{
    public static partial class Helper
    {

        public static LlmTransportConfig GetTransportProtocoll(LlmProvider Provider = LlmProvider.Gemini)
        {
            switch (Provider)
            {
                case LlmProvider.Gemini:
                    {
                        return new(
                            ApiVersionOrBaseUrl: "https:generativelanguage.googleapis.com/v1",
                            ModelId: "gemini-3.5-flash-lite",
                            Temperature: 0.5,
                            MaxTokens: 2048,
                            UseGoogleSearch: false
                        );
                    }
                case LlmProvider.NvidiaNemotron:
                    {

                        return new(
                            ApiVersionOrBaseUrl: "https://integrate.api.nvidia.com/v1",
                            ModelId: "nvidia/nemotron-3.5-lightning-30b-a3b",
                            Temperature: 0.2,
                            MaxTokens: 2048,
                            UseGoogleSearch: false
                        );
                    }
                case LlmProvider.Groq:
                    {
                        return new(
                                ApiVersionOrBaseUrl: "https://api.groq.com/openai/v1",
                                ModelId: "openai/gpt-oss-20b",
                                Temperature: 0.2,
                                MaxTokens: 2048,
                                UseGoogleSearch: false
                            );
                    }
                default:
                    {
                        return new(
                              ApiVersionOrBaseUrl: "https://integrate.api.nvidia.com/v1",
                              ModelId: "nvidia/nemotron-3.5-lightning-30b-a3b",
                              Temperature: 0.2,
                              MaxTokens: 2048,
                              UseGoogleSearch: false
                          );
                    }
            }

        }



        public static string StripCodeFences(string text)
        {
            string s = text.Trim();
            if (!s.StartsWith("```", StringComparison.Ordinal))
                return s;

            int firstNewLine = s.IndexOf('\n');
            if (firstNewLine >= 0)
                s = s[(firstNewLine + 1)..];

            int lastFence = s.LastIndexOf("```", StringComparison.Ordinal);
            if (lastFence >= 0)
                s = s[..lastFence];

            return s.Trim();
        }

        public static string StripCodeFencesAlternative(string text)
        {
            string t = text.Trim();
            if (!t.StartsWith("```", StringComparison.Ordinal))
                return t;

            int firstNewline = t.IndexOf('\n');
            if (firstNewline >= 0)
                t = t[(firstNewline + 1)..];

            int lastFence = t.LastIndexOf("```", StringComparison.Ordinal);
            return lastFence >= 0 ? t[..lastFence].Trim() : t;
        }
        public static readonly JsonSerializerOptions AIReadOpts = new()
        {
            PropertyNameCaseInsensitive = true
        };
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
                config.ListConfig.Input = "Erstelle eine Liste vielfältiger, eigenständiger Geschäftsmodelle.";
                config.ListConfig.Aufgabe = "Erstelle eine Liste vielfältiger, eigenständiger Geschäftsmodelle auf Basis des Inputs des Nutzers auf Deutsch";

                // Ki Optimierung 
                config.OptimizerConfig.IsItemOptimizerActive = true;

                // Ki Entwicklung 
                config.DeveloperConfig.IsItemDeveloperActive = true;
                config.DeveloperConfig.ToCreateAndAssignItemType = "Element";
                config.DeveloperConfig.Title = "Geschäftsmodell weiter entwickeln";
                config.DeveloperConfig.Description = "Erstellt eine Reihe von Einträgen basierend auf den Strukturelementen des Business Model Canvas.";
                config.DeveloperConfig.Input = "Erstelle ein Geschäftsmodell auf Basis des Business Modell Canvas";
                config.DeveloperConfig.Aufgabe = "Erstelle Einträge für das Business Model Canvas auf Deutsch.";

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

            // the Business DEVELOPer 
            if (ItemType == "Land")
            {
                // Liste 
                config.ListConfig.IsListGeneratorActive = true;
                config.ListConfig.Title = "Länder identifizieren";
                config.ListConfig.Input = "Identifiziere Länder in Bezug auf den Kontext.";
                config.ListConfig.Kontext = "";
                config.ListConfig.Kontext_Placeholder = "Formulieren Sie Kriterien für die Identifizierung von Ländern etc.";
                config.ListConfig.Role = "IHK Berater, Unternehmensberater";
                config.ListConfig.Aufgabe = "Recherchiere Länder auf Basis des Inputs des Nutzer und des Kontextes auf Deutsch.";

                // Ki Entwicklung 
                config.DeveloperConfig.IsItemDeveloperActive = true;
                config.DeveloperConfig.ToCreateAndAssignItemType = "Region";
                config.DeveloperConfig.Rolle = "Wirtschaftsforscher";
                config.DeveloperConfig.Title = "Land mit Regionen entwickeln";
                config.DeveloperConfig.Description = "Identifiziert Regionen im Land die den Anforderungen entsprechen.";
                config.DeveloperConfig.Input = "Recherchiere und identifiziere geografische Gebiete (z.B. Regionen, Bundesländer, etc.)";
                config.DeveloperConfig.Aufgabe = "Recherchiere und identifiziere geografische Gebiete (z.B. Regionen, Bundesländer, etc.) im genannten Land in Bezug auf den Kontext und den Input des Nutzers.";

            }
            if (ItemType == "Region")
            {
                // Ki Entwicklung 
                config.DeveloperConfig.IsItemDeveloperActive = true;
                config.DeveloperConfig.ToCreateAndAssignItemType = "Stadt";
                config.DeveloperConfig.Rolle = "Wirtschaftsforscher";
                config.DeveloperConfig.Title = "Region mit Städten entwickeln";
                config.DeveloperConfig.Description = "Identifiziert Städte der genannten Region die den Anforderungen entsprechen.";
                config.DeveloperConfig.Input = "Recherchiere und identifiziere Städte";
                config.DeveloperConfig.Aufgabe = "Recherchiere und identifiziere Städte in der genannten Region in Bezug auf den Kontext und den Input des Nutzers.";
            }
            if (ItemType == "Stadt")
            {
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
                config.OptimizerConfig.Aufgabe = "Analysiere das Produkt indem du es in seine relevanten Bestandteile zerlegst, am Markt verbesserte Eigenschaften recherchierst und die Definition des Produktes unter Berücksichtigung des Input des Nutzers und des Kontext neu zusammensetzt und angemessen formulierst.";
                config.OptimizerConfig.Input = "Analysiere das Produkt indem du es in seine relevanten Bestandteile zerlegst, am Markt verbesserte Eigenschaften recherchierst und die Definition des Produktes unter Berücksichtigung des Input des Nutzers und des Kontext neu zusammensetzt und angemessen formulierst.";
                config.OptimizerConfig.Kontext = "Anmerkung: Behalte die bisherige Formulierung (Sachverhalt) größtenteils bei und füge die Optimierung an\n";
                config.OptimizerConfig.Kontext_Placeholder = "Formulieren sie Aspekte die am Produkt verbessert werden müssen.";

                // Ki Entwicklung 
                config.DeveloperConfig.IsItemDeveloperActive = true;
                config.DeveloperConfig.ToCreateAndAssignItemType = "Feature";
                config.DeveloperConfig.Title = "Produkt mit Features entwickeln";
                config.DeveloperConfig.Description = "Entwickelt eine Reihe von Features basierend auf der Produktdefinition.";
                config.DeveloperConfig.Input = "Recherchiere Features die für das Produkt im Rahmen des Kontext durch den Nutzer angemessen und erwartbar sind.";
                config.DeveloperConfig.Aufgabe = "Recherchiere Features die für das Produkt im Rahmen des Kontext durch den Nutzer angemessen und erwartbar sind.";

                // KI Q&A 
                config.QAConfig.IsItemQAActive = true;
                config.QAConfig.Input = "Wo siehst du bei diesem Produkt Verbesserungsbedarf, Optionen und Potenziale auch in Bezug auf Konkurrenzprodukte?";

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

            // the Marketing 
            if (ItemType == "Brand")
            {
                // Liste 
                config.ListConfig.IsListGeneratorActive = true;
                config.ListConfig.Title = "Marken erarbeiten";
                config.ListConfig.Input = "Erstelle eine Marke in Bezug auf den Kontext.";
                config.ListConfig.Kontext = "";
                config.ListConfig.Kontext_Placeholder = "Formulieren Sie Eigenschaften der Marke wie Branche: ..., Zielgruppe: ..., Markt: ..., etc.";
                config.ListConfig.Role = "Marketingexperte, Unternehmensberater";
                config.ListConfig.Aufgabe = "Erstelle eine Liste vielfältiger, eigenständiger Marken auf Basis des Inputs des Nutzer und des Kontextes auf Deutsch";

                // KI Q&A 
                config.QAConfig.IsItemQAActive = true;
                config.QAConfig.Input = "Was ist notwendig um diese Markt zu Erfolg zu führen?";

            }
            if (ItemType == "Campagin")
            {
                // Liste 
                config.ListConfig.IsListGeneratorActive = true;
                config.ListConfig.Title = "Kampagne erarbeiten";
                config.ListConfig.Input = "Erstelle eine Marketing-Kampagne in Bezug auf den Kontext.";
                config.ListConfig.Kontext = "";
                config.ListConfig.Kontext_Placeholder = "Formulieren Sie Eigenschaften wie Zielgruppe: ..., Markt: ..., Medium: ..., etc.";
                config.ListConfig.Role = "Marketingexperte, Unternehmensberater";
                config.ListConfig.Aufgabe = "Erstelle eine Liste vielfältiger, aktuell moderner Marketingkampagnen auf Basis des Inputs des Nutzer und des Kontextes auf Deutsch";

                // KI Q&A 
                config.QAConfig.IsItemQAActive = true;
                config.QAConfig.Input = "Welche Kennzahlen sind sinnvoll um diese Kampagne angemessen zu überwachen?";
            }
            if (ItemType == "Wettbewerber")
            {
                // Liste 
                config.ListConfig.IsListGeneratorActive = true;
                config.ListConfig.Title = "Konkurrenten recherchieren";
                config.ListConfig.Input = "Recherchiere Konkurrenten im Internet in Bezug auf den Kontext";
                config.ListConfig.Kontext = "";
                config.ListConfig.Kontext_Placeholder = "Formulieren Sie ihr Unternehmen und ihre Produkte sowie Ort: ..., Branche: ..., etc.";
                config.ListConfig.Role = "Marktexperte, Unternehmensberater";
                config.ListConfig.Aufgabe = "Erstelle eine Liste im Internet recherchierter Konkurrenten auf Basis des Inputs des Nutzer und des Kontextes auf Deutsch";

                // Ki Entwicklung 
                config.DeveloperConfig.IsItemDeveloperActive = true;
                config.DeveloperConfig.ToCreateAndAssignItemType = "Alternative";
                config.DeveloperConfig.Title = "Die Produkte des Konkurrenten recherchieren";
                config.DeveloperConfig.Description = "Recherchiert und analysiert die wichtigsten Produkte des Konkurrenten.";
                config.DeveloperConfig.Input = "Recherchiere und analysiere die wichtigsten Produkte des genannten Konkurrenten im Internet und Nutzerforen und beschreibe, weshalb diese Produkte so erfolgreich und gut sind.";
                config.DeveloperConfig.Aufgabe = "Recherchiere und analysiere die wichtigsten Produkte des genannten Konkurrenten im Internet und Nutzerforen und beschreibe, weshalb diese Produkte so erfolgreich und gut sind.";


                // KI Q&A 
                config.QAConfig.IsItemQAActive = true;
                config.QAConfig.Input = "Was macht diesen Konkurrenten so besonders?";
            }
            if (ItemType == "Alternative")
            {
                // Liste 
                config.ListConfig.IsListGeneratorActive = true;
                config.ListConfig.Title = "Produkte recherchieren";
                config.ListConfig.Input = "Recherchiere Produkte von Unternehmen und Konkurrenten im Internet in Bezug auf den Kontext";
                config.ListConfig.Kontext = "";
                config.ListConfig.Kontext_Placeholder = "Formulieren Sie den Konkurrenten mit Url: ... Bezeichnung: ... oder Marke: ..., Ort: ... etc.";
                config.ListConfig.Role = "Marktexperte, Unternehmensberater";
                config.ListConfig.Aufgabe = "Erstelle eine Liste im Internet recherchierter Produkte von Konkurrenten auf Basis des Inputs des Nutzer und des Kontextes auf Deutsch";

                // KI Q&A 
                config.QAConfig.IsItemQAActive = true;
                config.QAConfig.Input = "Was macht diese Produkte so besonders?";
            }

            if (ItemType == "TargetGroup")
            {
                // Liste 
                config.ListConfig.IsListGeneratorActive = true;
                config.ListConfig.Title = "Zielgruppen erarbeiten";
                config.ListConfig.Aufgabe = "Recherchiere mögliche Zielgruppen im Internet und erarbeite eine Liste Basis des Inputs des Nutzer und des Kontextes auf Deutsch";
                config.ListConfig.Input = "Recherchiere und kreiere Zielgruppen im Internet in Bezug auf den Kontext";
                config.ListConfig.Kontext = "";
                config.ListConfig.Kontext_Placeholder = "Formulieren Sie Affinitätseigenschaften etc.";
                config.ListConfig.Role = "Marktexperte, Unternehmensberater";

                // KI Q&A 
                config.QAConfig.IsItemQAActive = true;
                config.QAConfig.Input = "Was unterscheidet diese Zielgruppe von anderen?";
            }



            return config;
        }

    }
}
