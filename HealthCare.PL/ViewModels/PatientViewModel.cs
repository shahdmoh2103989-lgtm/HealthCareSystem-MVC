using System.ComponentModel.DataAnnotations;

namespace HealthCare.PL.ViewModels
{
    public class PatientViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        [Range(0, 120)]
        public int Age { get; set; }

        public string? Address { get; set; }

        public IFormFile? Image { get; set; }

        public string? ImageName { get; set; }
    }
}