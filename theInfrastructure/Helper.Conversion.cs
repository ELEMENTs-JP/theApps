using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.NetworkInformation;
using System.Text;
using theGeneration;

namespace theInfrastructure
{
    public static partial class Helper
    {
        public static RssItem ToRssItem(this IDTO dto, IAppService app, string theme = "")
        {
            RssItem item = new();

            item.Title = dto.Title;
            item.Teaser = dto["Teaser"].ToSecureString();
            item.Description = dto.GetContent(app);
            item.Theme = theme;
            item.PublishDate = dto["Date"].ToSecureDateTime();

            // Quelle 
            item.Source = dto["Source"].ToSecureString();

            // Link 
            item.Link = dto["Link"].ToSecureString();

            // Bild 
            item.ImageUrl = dto["ImageUrl"].ToSecureString();
            return item;
        }
        public static List<IDTO> ToIDTO(this List<string> items)
        {
            List<IDTO> result = new();
            foreach (string item in items)
            {
                DTO dto = new DTO();
                dto.MasterGUID = Guid.NewGuid();
                dto.GUID = Guid.NewGuid();
                dto.Title = item;
                dto.Content = item;
                result.Add(dto);
            }

            return result;
        }
        public static List<IDTO> ToIDTO(this IEnumerable<string> items)
        {
            List<IDTO> result = new();
            foreach (string item in items)
            {
                DTO dto = new DTO();
                dto.MasterGUID = Guid.NewGuid();
                dto.GUID = Guid.NewGuid();
                dto.Title = item;
                dto.Content = item;
                result.Add(dto);
            }

            return result;
        }

        public static Gem_GeneralDTO ToGemDTO(this IDTO dto, IAppService appService)
        {
            Gem_GeneralDTO newDTO = new();
            newDTO.GUID = dto.GUID;
            newDTO.Title = dto.Title;
            newDTO.Content = dto.GetContent(appService).ToSecureString();
            newDTO.ItemType = dto.ItemType;

            foreach (ItemProperty prop in dto.Properties)
            {
                Gem_ItemProperty newProp = new();
                newProp.Property = prop.Property;
                newProp.Value = prop.Value;

                newDTO.Properties.Add(newProp);
            }

            return newDTO;
        }
        public static List<Gem_GeneralDTO> ToGemDTO(this List<IDTO> dtos, IAppService appService)
        {
            List<Gem_GeneralDTO> items = new();


            foreach (IDTO dto in dtos)
            {
                items.Add(dto.ToGemDTO(appService));
            }

            return items;
        }

    }
}
