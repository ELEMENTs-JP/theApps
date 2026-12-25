using System;
using System.Collections.Generic;
using System.Text;

namespace theInfrastructure
{
    public class KiConfiguration
    {
        public KiListConfig ListConfig { get; set; } = new();
        public KiOptimizeConfig OptimizerConfig { get; set; } = new();
        public KiDeveloperConfig DeveloperConfig { get; set; } = new();
    }

    public class KiListConfig
    {
        /// Erstellt eine Reihe von Elementen
        public bool IsListGeneratorActive { get; set; } = false;
        public string Title { get; set; } = "Einträge erstellen";
        public string Description { get; set; } = "Dieser Generator entwickelt eine flache Liste unterschiedlicher Geschäftsmodelle auf Basis der Anweisung und des Kontextes.";
        public string Input { get; set; } = "Erstelle eine Reihe von vielfältigen Geschäftsmodellen auf Basis des Business Model Canvas.";
        public string Kontext { get; set; } = "";
        public string Role { get; set; } = "";
        
        // Prompt 
        public string Aufgabe { get; set; } = "";
    }
    public class KiOptimizeConfig
    {
        /// Optimiert die Formulierung des Content 
        public bool IsItemOptimizerActive { get; set; } = false;
    }
    public class KiDeveloperConfig
    {
        /// Entwickelt den Eintrag inhaltlich und strukturell weiter 
        public bool IsItemDeveloperActive { get; set; } = false;
    }
}
