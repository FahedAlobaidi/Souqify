using Souqify.Domain.Entities.Enums;

namespace Souqify.Application.DTOs.Category
{
    // One filterable question in the sidebar, like "Video Memory".
    public class SpecFilterGroupDto
    {
        public string Key { get; set; } = string.Empty;     // "vram_gb", the UI builds spec.vram_gb=... from it

        public string Name { get; set; } = string.Empty;    // "Video Memory"

        public string? Unit { get; set; }                   // "GB", or null

        public SpecDataType DataType { get; set; }          // tells the UI to draw checkboxes, or a slider for Number

        public decimal? Min { get; set; }                   // Number questions only, the lowest answer. null for the others

        public decimal? Max { get; set; }                   // Number questions only, the highest answer

        public List<SpecFilterChoiceDto> Choices { get; set; } = new List<SpecFilterChoiceDto>();   // only choices with count > 0
    }
}
