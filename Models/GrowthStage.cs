using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartGardeningAssistant.Models
{
    public class GrowthStage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("Plant")]
        public int PlantId { get; set; }

        [Required(ErrorMessage = "Stage name is required")]
        [Display(Name = "Stage Name")]
        public string StageName { get; set; } = string.Empty;

        [Display(Name = "Stage Duration (days)")]
        [Range(1, 365)]
        public int DurationDays { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Care Instructions")]
        public string CareInstructions { get; set; } = string.Empty;

        [Display(Name = "Order")]
        public int StageOrder { get; set; }

        // Navigation property
        public virtual Plant? Plant { get; set; }
    }
}