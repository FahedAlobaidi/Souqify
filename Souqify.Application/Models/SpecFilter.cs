
namespace Souqify.Application.Models
{
    public class SpecFilter
    {
        public string Key { get; set; } = "";              // "vram_gb"
        public List<string> Values { get; set; } = new();  // ["rtx-5070", "rx-9070-xt"]
        public decimal? Min { get; set; }                  // 16
        public decimal? Max { get; set; }                  // 24
    }
}
