
namespace Souqify.Application.Models
{
    // One spec filter after it was checked against the category form. Only Ids and real values, no URL text.
    public class SpecValue
    {
        public List<Guid> SpecOptionIds { get; set; } = new();     // Option / MultiOption: the Ids of the ticked options

        public List<decimal> NumberValues { get; set; } = new();   // Number checkboxes: spec.vram_gb=12,16

        public decimal? Min { get; set; }                          // Number range: spec.vram_gb.min=12

        public decimal? Max { get; set; }                          // Number range: spec.vram_gb.max=16

        public bool? BoolValue { get; set; }                       // Boolean: spec.has_rgb=true
    }
}
