
using Souqify.Application.DTOs.Category;

namespace Souqify.Application.Helpers
{
    public static class CategoryTreeHelper
    {
        // The category with this slug plus every category under it, at any depth.
        // "computer-hardware" -> its own id and the ids of Graphic Cards, Motherboards, PC Cases...
        // A last-level category gives a list with only its own id.
        // Returns null when no category has this slug, so each caller decides its own error (400 or 404).
        public static List<Guid>? GetCategoryAndDescendantIds(IEnumerable<CategoryDto> categories, string slug)
        {
            var root = categories.FirstOrDefault(c => c.Slug == slug);

            if (root == null)
                return null;

            var childrenByParent = categories.Where(c => c.ParentId.HasValue).ToLookup(c => c.ParentId!.Value, c => c.Id);

            var result = new HashSet<Guid>();
            var toVisit = new Queue<Guid>();

            toVisit.Enqueue(root.Id);

            while (toVisit.Count > 0)
            {
                var currentId = toVisit.Dequeue();

                if (!result.Add(currentId))
                    continue;

                foreach (var childId in childrenByParent[currentId])
                {
                    toVisit.Enqueue(childId);
                }
            }

            return result.ToList();
        }
    }
}
