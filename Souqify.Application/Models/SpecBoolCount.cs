

namespace Souqify.Application.Models
{
    // CAT-6: how many active products in a category answered yes (or no) to one yes/no question, like wifi = true -> 4.
    public class SpecBoolCount
    {
        public Guid SpecAttributeId { get; set; }

        public bool Value { get; set; }

        public int Count { get; set; }
    }
}
