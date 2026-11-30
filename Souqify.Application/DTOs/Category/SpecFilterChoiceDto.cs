
namespace Souqify.Application.DTOs.Category
{
    // One checkbox in a question's group, like "RTX 5070 (3)".
    // Slug is the exact text CAT-5 accepts after spec.{Key}=, for every kind of question:
    // Option / MultiOption: "rtx-5070"    Number: "12"    Boolean: "true" or "false"
    public class SpecFilterChoiceDto
    {
        public string Slug { get; set; } = string.Empty;    // "rtx-5070"

        public string Value { get; set; } = string.Empty;   // "RTX 5070", what the customer reads. Boolean: "Yes" / "No"

        public int Count { get; set; }                      // active products in this category with this answer
    }
}
