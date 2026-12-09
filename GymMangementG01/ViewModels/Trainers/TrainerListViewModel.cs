using GymMangementG01.Entities.Enums;

namespace GymMangement.ViewModels.Trainers
{
    public class TrainerListViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Specialty { get; set; } = default!; 
        public string FullAddress { get; set; } = default!;
    }
}
