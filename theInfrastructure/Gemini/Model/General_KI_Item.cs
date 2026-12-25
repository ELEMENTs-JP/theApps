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
    }

    //public sealed class Gem_BM_Elem
    //{
    //    [JsonPropertyName("nr")]
    //    public int Nr { get; set; }

    //    [JsonPropertyName("titel")]
    //    public string Titel { get; set; } = string.Empty;

    //    [JsonPropertyName("kategorie")]
    //    public string Kategorie { get; set; } = string.Empty;

    //    [JsonPropertyName("description")]
    //    public string Description { get; set; } = string.Empty;
    //}

    //public sealed class Gem_BusinessModelListItem
    //{
    //    [JsonPropertyName("nr")]
    //    public int Nr { get; set; }

    //    [JsonPropertyName("titel")]
    //    public string Titel { get; set; } = string.Empty;

    //    [JsonPropertyName("kategorie")]
    //    public string Kategorie { get; set; } = string.Empty;

    //    [JsonPropertyName("description")]
    //    public string Description { get; set; } = string.Empty;
    //}



}
