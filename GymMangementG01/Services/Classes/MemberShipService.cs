using AutoMapper;
using GymMangement.Services.Interfaces;
using GymMangement.ViewModels.MemberShips;
using GymMangementG01.Repositoires.Interfaces;

namespace GymMangement.Services.Classes
{
    public class MemberShipService:IMemberShipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;

        public MemberShipService(IMemberShipRepository memberShipRepository ,IMapper mapper)
        {
            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            //Active memberships only
            // await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(m=>m.EndDate > DateTime.Now,ct: ct);

            var membership = await _memberShipRepository.GetAllMembershipsWithMemberAndPlanAsync(ct: ct);

            return  _mapper.Map<IEnumerable<MemberShipViewModel>>(membership);
        }
    }
}
