using AutoMapper.Execution;
using GymMangement.Repositoires.Interfaces;
using GymMangement.Services.Interfaces;
using GymMangement.ViewModels;
using GymMangementG01.Entities;
using GymMangementG01.Repositoires.Classes;
using GymMangementG01.Repositoires.Interfaces;

namespace GymMangement.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IGenaricRepository<GymMangementG01.Entities.Member> _memberRepository;
        private readonly IGenaricRepository<Trainer> _trainerRepository;
        private readonly IGenaricRepository<Session> _sessionRepository;
        private readonly IPlanRepository _planRepository;

        public AnalyticsService(IGenaricRepository<GymMangementG01.Entities.Member> memberRepository, IGenaricRepository<Trainer> trainerRepository,
            IGenaricRepository<Session> sessionRepository, IPlanRepository planRepository)
        {
            _memberRepository = memberRepository;
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _planRepository = planRepository;
        }
        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var activePlans = await _planRepository.GetAllAsync(p => p.IsActive, ct);

            return new AnalyticsViewModel
            {
                TotalMembers = await _memberRepository.CountAsync(ct: ct),
                ActiveMembers = await _memberRepository.CountAsync(m => m.MemberSubscriptions.Any(s => s.StartDate <= now && s.EndDate > now), ct),
                TotalTrainers = await _trainerRepository.CountAsync(ct: ct),
                ActivePlans = activePlans.Count(),
                UpcomingSessions = await _sessionRepository.CountAsync(s => s.StartDate > now, ct),
                OngoingSessions = await _sessionRepository.CountAsync(s => s.StartDate <= now && s.EndDate > now, ct),
                CompletedSessions = await _sessionRepository.CountAsync(s => s.EndDate <= now, ct),
            };
        }
    }
}
