using GymMangementG01.Entities.Enums;

namespace GymMangement.ViewModels.Trainers
{
    public class TrainerDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Gender { get; set; } = default!;
        public string DateOfBirth { get; set; } = default!; 
        public string Specialties { get; set; } = default!;
        public string HireDate { get; set; } = default!; 
        public string FullAddress { get; set; } = default!;
        public int SessionsCount { get; set; }
    }
}
