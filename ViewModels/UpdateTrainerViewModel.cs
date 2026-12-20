using GymManagement.Models;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels
{
    public class UpdateTrainerViewModel
    {
        public int Id { get; set; }

        // shown read-only, not updated
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must be a valid Egyptian number")]
        public string Phone { get; set; } = string.Empty;

        [Range(1, 9000, ErrorMessage = "Building number must be positive")]
        [Display(Name = "Building Number")]
        public int? BuildingNumber { get; set; }

        [StringLength(100)]
        public string? Street { get; set; }

        [StringLength(50)]
        public string? City { get; set; }

        // shown read-only, not updated
        [DataType(DataType.Date)]
        [Display(Name = "Hire Date")]
        public DateTime HireDate { get; set; }

        [Required]
        [Range(0, 4, ErrorMessage = "Specialty is required")]
        [Display(Name = "Specialty")]
        public TrainerSpeciality Speciality { get; set; }
    }
}
