namespace GymMangement.ViewModels.Session
{
    public class SessionListViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = default!;
        public string TrainerName { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity { get; set; }
        public string TimeRangeDisplay => $"{StartDate:hh:mm tt} - {EndDate:hh:mm tt}";

        public string Status { get; set; } = default!;

    }
}

