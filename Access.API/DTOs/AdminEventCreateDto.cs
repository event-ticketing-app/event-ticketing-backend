using System.ComponentModel.DataAnnotations;

namespace Access.API.DTOs
{
    public class AdminEventCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        [Range(0, double.MaxValue)]
                public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        [MaxLength(200)]
        public string Location { get; set; } = string.Empty;
        [Range(-90, 90)]
        public double? Latitude { get; set; }
        [Range(-180, 180)]
        public double? Longitude { get; set; }
        [Range(0, int.MaxValue)]
                public int TicketCapacity { get; set; }
        public int OrganizerId { get; set; }
    }
}