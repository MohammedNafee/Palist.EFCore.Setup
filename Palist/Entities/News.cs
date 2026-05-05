namespace PALIST1.Entities
{
    public class News
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public DateTime PublishedAt { get; set; } = DateTime.UtcNow;

        public int CreatedById { get; set; }
        public ApplicationUser CreatedBy { get; set; } = null!;
    }


}
