using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Plans
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Name")]
        public string PlanName { get; set; } = default!;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200 characters")]
        public string Description { get; set; } = default!;

        [Display(Name = "Duration (Days)")]
        [Required(ErrorMessage = "Duration is required")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365")]
        public int DurationDays { get; set; }

        [Display(Name = "Price (EGP)")]
        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be a positive value")]
        public decimal Price { get; set; }


    }
}
