using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.DependencyInjection;

namespace theInfrastructure
{
    public sealed class AiServiceRouter
    {
        private readonly IServiceProvider _services;

        public AiServiceRouter(IServiceProvider services) => _services = services;

        public ICentralAiService Resolve(LlmProvider provider) =>
            _services.GetKeyedService<ICentralAiService>(provider)
            ?? throw new InvalidOperationException($"Kein ICentralAiService für Provider '{provider}' registriert.");
    }

    public interface IKiConfigPart
    {
        string Input { get; set; } 
        string Aufgabe { get; set; } 
    }
    public class KiConfiguration
    {
        public KiListConfig ListConfig { get; set; } = new();
        public KiOptimizeConfig OptimizerConfig { get; set; } = new();
        public KiDeveloperConfig DeveloperConfig { get; set; } = new();
        public KiQuestionAnswerConfig QAConfig { get; set; } = new();
        public KiTasksConfig RelatedConfig { get; set; } = new();
    }

    public class KiListConfig
    {
        /// Erstellt eine Reihe von Elementen
        public bool IsListGeneratorActive { get; set; } = false;
        public string Title { get; set; } = "Einträge erstellen";
        public string Description { get; set; } = "Dieser Generator entwickelt eine flache Liste unterschiedlicher Einträge auf Basis der Anweisung und des Kontextes.";
        public string Kontext { get; set; } = "";
        public string Kontext_Placeholder { get; set; } = "";
        public string Role { get; set; } = "";
        
        // Prompt 
        public string Input { get; set; } = "";
        public string Aufgabe { get; set; } = "";
    }
    public class KiOptimizeConfig
    {
        /// Optimiert die Formulierung des Content 
        public bool IsItemOptimizerActive { get; set; } = false;
        public string Input { get; set; } = "Analysiere den gegenwärtigen Sachverhalt, extrahiere wesentliche Aspekte, erweitere den Sachverhalt um zusätzliche wesentliche Aspekte, stimme die Aspekte bzw. Sachverhalte aufeinander ab, prüfe insgesamt auf Stimmigkeit und formuliere den Sachverhalt vergleichbar neu.";
        public string Aufgabe { get; set; } = "Analysiere den gegenwärtigen Sachverhalt, extrahiere wesentliche Aspekte, erweitere den Sachverhalt um zusätzliche wesentliche Aspekte, stimme die Aspekte bzw. Sachverhalte aufeinander ab, prüfe insgesamt auf Stimmigkeit und formuliere den Sachverhalt vergleichbar neu.";
        public string Kontext { get; set; } = "Anmerkung: Behalte die bisherige Formulierung (Sachverhalt) größtenteils bei und füge die Optimierung an\n";
        public string Kontext_Placeholder { get; set; } = string.Empty;
        public string Rolle { get; set; } = string.Empty;
    }
    public class KiDeveloperConfig
    {
        /// Entwickelt den Eintrag inhaltlich und strukturell weiter 
        public bool IsItemDeveloperActive { get; set; } = false;
        public string ToCreateAndAssignItemType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Input { get; set; } = string.Empty;
        // Prompt 
        public string Aufgabe { get; set; } = "";
        public string Rolle { get; set; } = "";
    }
    public class KiQuestionAnswerConfig
    {
        /// Beantwortet Fragen zu dem Eintrag
        public bool IsItemQAActive { get; set; } = false;
        public string Title { get; set; } = "Q&A";
        public string Description { get; set; } = "Beantwortet Fragen zum Eintrag";

        
        public string Input { get; set; } = "Was für Konsequenzen hat dieser Sachverhalt?";
        // Prompt 
        public string Aufgabe { get; set; } = "Beantworte die folgende Frage aus verschiedenen, sinnvoll passenden Perspektiven / Kategorien.";
        public string Unteraufgabe { get; set; } = "Identifiziere und konstruiere die Kategorien zuerst selbstständig anhand der Frage und des Kontexts (z. B. Strategisch, Rechtlich, Finanziell, Technisch, Risiko, betriebswirtschaftlich, makroökonomisch).";
        public string Role { get; set; } = "Experte auf dem Fachgebiet";
        public int Anzahl_Perspektiven { get; set; } = 3;
        public int Anzahl_Woerter { get; set; } = 50;
    }

    public class KiTasksConfig
    {
        public bool IsTasksKiActive { get; set; } = true;
        public string Title { get; set; } = "Aufgaben erstellen";
        public string Aufgabe { get; set; } = "Erstelle eine Reihe von umsetzbaren Aufgaben die notwendig sind um den Sachverhalt umzusetzen.";
        public string Input { get; set; } = "Erstelle Aufgaben um das Projekt aufzusetzen.";
        public string Kontext { get; set; } = "";
        public string Rolle { get; set; } = "Projektmitarbeiter";
        public int Anzahl_Tasks { get; set; } = 5;
        public int Anzahl_Woerter { get; set; } = 50;
    }
}
