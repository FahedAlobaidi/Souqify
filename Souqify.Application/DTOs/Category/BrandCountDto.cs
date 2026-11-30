
namespace Souqify.Application.DTOs.Category
{
    // One brand in the sidebar, like "ASUS (3)". The UI sends it back as brand=ASUS.
    public class BrandCountDto
    {
        public string Brand { get; set; } = string.Empty;   // "ASUS"

        public int Count { get; set; }                      // active products with this brand
    }
}
