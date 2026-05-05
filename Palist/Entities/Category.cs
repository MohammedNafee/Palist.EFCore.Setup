using PALIST1.Entities;

namespace Palist.Entities
{
    public class Category
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        // Optional: relationship with Opportunities (or others)
        public ICollection<Opportunity> Opportunities { get; set; } = new List<Opportunity>();
    }


}
