using System.ComponentModel.DataAnnotations;

namespace GymMangement.ViewModels.Session
{
    public class EditSessionViewModel
    {
        public int Id { get; set; } 

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Trainer is required")]
        public int TrainerId { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        public DateTime EndDate { get; set; }

      
    }
}
