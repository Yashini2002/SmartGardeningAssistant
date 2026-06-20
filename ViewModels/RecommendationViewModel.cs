using System.ComponentModel.DataAnnotations;

namespace SmartGardeningAssistant.ViewModels
{
    public class RecommendationViewModel
    {
        [Required]
        [Display(Name = "Available Space (sq ft)")]
        [Range(1, 10000, ErrorMessage = "Please enter a valid space (1-10000 sq ft)")]
        public double SpaceAvailable { get; set; }

        [Required]
        [Display(Name = "Sunlight Condition")]
        public string Sunlight { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Watering Frequency")]
        public string Watering { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Soil Type")]
        public string SoilType { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Growing Season")]
        public string GrowingSeason { get; set; } = string.Empty;
    }
}