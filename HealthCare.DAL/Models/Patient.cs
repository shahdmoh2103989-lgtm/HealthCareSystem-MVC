using System.ComponentModel.DataAnnotations;

namespace HealthCare.DAL.Models
{
    public class Patient : BaseEntity
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        public int Age { get; set; }

        public string? Address { get; set; }

        public string? ImageName { get; set; }

        public ICollection<Appointment> Appointments { get; set; }
            = new List<Appointment>();
    }
}