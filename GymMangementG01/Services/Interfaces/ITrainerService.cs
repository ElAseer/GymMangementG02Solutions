using GymMangement.ViewModels.Trainers;

namespace GymMangement.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerListViewModel>> GetAllTrainersAsync(CancellationToken ct = default);
        Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default);
        Task<bool> UpdateTrainerAsync(int id, EditTrainerViewModel model, CancellationToken ct = default);
        Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default);


        Task<EditTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default);
    }
}
