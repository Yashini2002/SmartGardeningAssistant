using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartGardeningAssistant.Models
{
    public class Plant
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Plant name is required")]
        [Display(Name = "Plant Name")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Category")]
        public string Category { get; set; } = string.Empty;

        [Display(Name = "Scientific Name")]
        public string ScientificName { get; set; } = string.Empty;

        [Display(Name = "Growing Season")]
        public string GrowingSeason { get; set; } = string.Empty;

        [Display(Name = "Days to Maturity")]
        [Range(1, 1000)]
        public int DaysToMaturity { get; set; }

        [Display(Name = "Space Required (sq ft per plant)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public double SpaceRequired { get; set; }

        [Display(Name = "Sunlight Required")]
        public string SunlightRequired { get; set; } = string.Empty;

        [Display(Name = "Water Requirement")]
        public string WaterRequirement { get; set; } = string.Empty;

        [Display(Name = "Soil Type")]
        public string SoilType { get; set; } = string.Empty;

        [Display(Name = "Planting Depth (inches)")]
        public double PlantingDepth { get; set; }

        [Display(Name = "Plant Spacing (inches)")]
        public double PlantSpacing { get; set; }

        [Display(Name = "Description")]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Growing Instructions")]
        [StringLength(2000)]
        public string GrowingInstructions { get; set; } = string.Empty;

        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Is Popular")]
        public bool IsPopular { get; set; }

        // Navigation property for growth stages
        public virtual ICollection<GrowthStage>? GrowthStages { get; set; }
    }
}