using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartGardeningAssistant.Models
{
    public class UserPlant
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PlantId { get; set; }

        [Required]
        [Display(Name = "Plant Name")]
        [StringLength(100)]
        public string PlantName { get; set; } = string.Empty;

        [Display(Name = "Date Planted")]
        [DataType(DataType.Date)]
        public DateTime DatePlanted { get; set; } = DateTime.Now;

        [Display(Name = "Current Stage")]
        public string CurrentStage { get; set; } = string.Empty;

        [Display(Name = "Notes")]
        [StringLength(500)]
        public string? Notes { get; set; }

        [Display(Name = "Space Used (sq ft)")]
        public double SpaceUsed { get; set; }

        [Display(Name = "Last Watered")]
        [DataType(DataType.Date)]
        public DateTime? LastWatered { get; set; }

        [Display(Name = "Is Harvested")]
        public bool IsHarvested { get; set; }

        [Display(Name = "Notes")]
        public string? UserNotes { get; set; }

        // Navigation property
        [ForeignKey("PlantId")]
        public virtual Plant? Plant { get; set; }
    }
}