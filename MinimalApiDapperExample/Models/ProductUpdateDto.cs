namespace MinimalApiDapperExample.Models
{
    public class ProductUpdateDto
    {
        public string? Name { get; set; } = default!;
        public string? Description { get; set; }
        public decimal? Price { get; set; }

        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
         
    }
}