using AutoMapper;
using GymMangement.Repositoires.Interfaces;
using GymMangement.Services.Interfaces;
using GymMangement.ViewModels.Session;
using GymMangementG01.Entities;
using System.Net.NetworkInformation;

namespace GymMangement.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;
        private readonly ITrainerRepository _trainerRepository;

        public SessionService(ISessionRepository sessionRepository, IMapper mapper ,ITrainerRepository trainerRepository)
        {
            _sessionRepository = sessionRepository;
            _mapper = mapper;
            _trainerRepository = trainerRepository;
        }

      

        public async Task<IEnumerable<SessionListViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetAllSessionsWithTrainerAsync(ct);


            var ViewModels = sessions.Select(sessions =>
             {
                 var VM = _mapper.Map<SessionListViewModel>(sessions);

                 if (sessions.StartDate > DateTime.Now)
                     VM.Status = "Upcoming";
                 else if (sessions.EndDate < DateTime.Now)
                     VM.Status = "Completed";
                 else
                     VM.Status = "Ongoing";

                 return VM;
             });

            return ViewModels;
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (!await _trainerRepository.AnyAsync(t => t.Id == model.TrainerId , ct)) return false;

            if(model.StartDate  <= DateTime.Now)
                return false;
            if(model.EndDate <= model.StartDate)
                return false;

            if(await _sessionRepository.IsTrainerBusyAsync(model.TrainerId ,model.StartDate,model.EndDate, ignoreSessionId: null, ct)) return false;

            var session = _mapper.Map<Session>(model);

            var result = await _sessionRepository.AddAsync(session, ct);

            return result > 0;
                
        }

        public async Task<IEnumerable<Trainer>> GetTrainersForDropdownAsync(CancellationToken ct = default)
        {
           return await _trainerRepository.GetAllAsync(ct);
        }

        public async Task<SessionDetailsViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetSessionWithTrainerAsync(id, ct);

            if(session == null) return null;

            var viewModel = _mapper.Map<SessionDetailsViewModel>(session);

            if (session.StartDate > DateTime.Now)
             viewModel.Status = "Upcoming";
            else if (session.EndDate < DateTime.Now)
                viewModel.Status = "Completed";
            else
                viewModel.Status = "Ongoing";

            return viewModel;
           
        }

        public async Task<EditSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s=>s.Id == id ,tracking:false,ct:ct);

            if( session == null  || session.StartDate <= DateTime.Now) return null;

            var model = _mapper.Map<EditSessionViewModel>(session);

            return model;


        }

        public async Task<bool> UpdateSessionAsync(int id, EditSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, tracking: true, ct);

            if(session is null) return false;

            if(session.StartDate <= DateTime.Now) return false;

            if(! await _trainerRepository.AnyAsync(t=>t.Id == model.TrainerId , ct)) return false;

            if (model.StartDate <= DateTime.Now) return false;
            if (model.EndDate <= model.StartDate) return false;

            if( await _sessionRepository.IsTrainerBusyAsync(model.TrainerId ,model.StartDate ,model.EndDate,session.Id ,ct)) return false;

            _mapper.Map(model, session);

            return await _sessionRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s=>s.Id == id, tracking: true, ct);

            if( session is null) return false;

            if(session.StartDate <= DateTime.Now && session.EndDate >= DateTime.Now) return false;

            var result = await _sessionRepository.DeleteAsync(session,ct);


            return result > 0;
        }
    }
}
