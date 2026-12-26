using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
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
    }

    public class KiListConfig
    {
        /// Erstellt eine Reihe von Elementen
        public bool IsListGeneratorActive { get; set; } = false;
        public string Title { get; set; } = "Einträge erstellen";
        public string Description { get; set; } = "Dieser Generator entwickelt eine flache Liste unterschiedlicher Geschäftsmodelle auf Basis der Anweisung und des Kontextes.";
        public string Kontext { get; set; } = "";
        public string Role { get; set; } = "";
        
        // Prompt 
        public string Input { get; set; } = "Erstelle eine Reihe von vielfältigen Geschäftsmodellen auf Basis des Business Model Canvas.";
        public string Aufgabe { get; set; } = "";
    }
    public class KiOptimizeConfig
    {
        /// Optimiert die Formulierung des Content 
        public bool IsItemOptimizerActive { get; set; } = false;
        public string Input { get; set; } = string.Empty;
        public string Aufgabe { get; set; } = "Analysiere den Sachverhalt, extrahiere wesentliche Aspekte, erweitere den Sachverhalt um zusätzliche wesentliche Aspekte und formuliere den Sachverhalt vergleichbar neu.";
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
    }
    public class KiQuestionAnswerConfig
    {
        /// Beantwortet Fragen zu dem Eintrag
        public bool IsItemQAActive { get; set; } = false;
        public string Title { get; set; } = "Q&A";
        public string Description { get; set; } = "Beantwortet Fragen zum Eintrag";

        
        public string Input { get; set; } = "Was für Konsequenzen hat dieser Sachverhalt?";
        // Prompt 
        public string Aufgabe { get; set; } = "";
        public string Role { get; set; } = "Experte auf dem Fachgebiet";
        public int Anzahl_Perspektiven { get; set; } = 3;
        public int Anzahl_Woerter { get; set; } = 50;
    }
}
