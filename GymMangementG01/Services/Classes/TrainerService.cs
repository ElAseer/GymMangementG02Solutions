using AutoMapper;
using GymMangement.Repositoires.Interfaces;
using GymMangement.Services.Interfaces;
using GymMangement.ViewModels.Trainers;
using GymMangementG01.Entities;

namespace GymMangement.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapperBase _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerListViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
           var trainers = await _trainerRepository.GetAllAsync(ct);

            var viewModel = _mapper.Map<IEnumerable<TrainerListViewModel>>(trainers);

            return  viewModel;
        }



        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
             var trainer =  await _trainerRepository.FirstOrDefaultAsync(t=>t.Id == id ,tracking:false ,ct);

            if(trainer is null) return null;

            var viewModel = _mapper.Map<TrainerDetailsViewModel>(trainer);

            return viewModel;


        }



        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if( await _trainerRepository.AnyAsync(t=>t.Email == model.Email)) return false;

            if( await _trainerRepository.AnyAsync(t=>t.Phone == model.Phone)) return false;

            var trainer = _mapper.Map<Trainer>(model);

            trainer.HireDate = DateTime.Now;

            var result = await _trainerRepository.AddAsync(trainer, ct) > 0;

            return result ;

        }


        public async Task<bool> UpdateTrainerAsync(int id, EditTrainerViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t=>t.Id == id ,tracking:true ,ct);

            if(trainer is null) return false;

            if( await _trainerRepository.AnyAsync(t=>t.Email==model.Email && t.Id  != id ,ct)) return false;

            if( await _trainerRepository.AnyAsync(t=>t.Phone==model.Phone && t.Id != id, ct)) return false;

            _mapper.Map(model , trainer);

            return await _trainerRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t=>t.Id==id ,tracking:true ,ct);

            if(trainer is null) return false;

            if (await _trainerRepository.HasFutureSessionsAsync( id, ct)) return false ;

            var result = await _trainerRepository.DeleteAsync(trainer ,ct);

            return result > 0;

        }

        public async Task<EditTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id ,ct:ct);

            if( trainer is null) return null;

          var model =  _mapper.Map<EditTrainerViewModel>(trainer);

            return model;
        }
    }
}
