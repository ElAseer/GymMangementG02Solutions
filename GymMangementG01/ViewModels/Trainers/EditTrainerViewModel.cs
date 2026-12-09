using GymMangementG01.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymMangement.ViewModels.Trainers
{
    public class EditTrainerViewModel
    {
       
        [Display(Name = "Full Name")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone is required")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Specialty is required")]
        public Specialties Specialties { get; set; }

        [Required(ErrorMessage = "Building number is required")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required")]
        public string Street { get; set; } = default!;

        [Required(ErrorMessage = "City is required")]
        public string City { get; set; } = default!;
    }
}
