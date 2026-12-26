using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace theInfrastructure
{
    public sealed class Gem_General_Result_Item
    {
        [JsonPropertyName("nr")]
        public int Nr { get; set; }

        [JsonPropertyName("titel")]
        public string Titel { get; set; } = string.Empty;

        [JsonPropertyName("kategorie")]
        public string Kategorie { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        // Erweiterte Felder (u. a. für ItemType == "Customer")
        [JsonPropertyName("strasse_haus_nr")]
        public string StrasseHausNr { get; set; } = string.Empty;

        [JsonPropertyName("plz_stadt")]
        public string PlzStadt { get; set; } = string.Empty;

        [JsonPropertyName("ansprechpartner")]
        public string Ansprechpartner { get; set; } = string.Empty;

        [JsonPropertyName("website")]
        public string Website { get; set; } = string.Empty;

        [JsonPropertyName("mail")]
        public string Mail { get; set; } = string.Empty;
    }






}
