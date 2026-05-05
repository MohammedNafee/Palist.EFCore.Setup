using Palist.Entities;

namespace PALIST1.Entities
{
    public class Opportunity
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;
        // Job, Training, Internship

        public string Location { get; set; } = string.Empty;
        public bool IsRemote { get; set; }

        public DateTime Deadline { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int CreatedById { get; set; }
        public ApplicationUser CreatedBy { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }


}
