using System.ComponentModel.DataAnnotations;

namespace GymMangement.ViewModels.Session
{
    public class CreateSessionViewModel
    {

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Trainer is required")]
        public int TrainerId { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Capacity is required")]
        [Range(1, 25, ErrorMessage = "Capacity must be between 1 and 25")]
        public int Capacity { get; set; }

    }
}
