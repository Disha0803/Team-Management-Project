using System.ComponentModel.DataAnnotations;

namespace TeamMgmtAPI.Models.DTOs
{
    public class PlayerUpdateDto
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        [Range(6, 100)]
        public int Age { get; set; }

        [Required, StringLength(50)]
        public string Category { get; set; } = null!;

        [Range(0.0, double.MaxValue)]
        public decimal BiddingPrice { get; set; }

        public int? TeamId { get; set; }
    }
}
