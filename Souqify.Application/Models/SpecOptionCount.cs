

namespace Souqify.Application.Models
{
    // CAT-6: how many active products in a category picked one option, like o1 (RTX 5070) -> 3.
    public class SpecOptionCount
    {
        public Guid OptionId { get; set; }

        public int Count { get; set; }
    }
}
