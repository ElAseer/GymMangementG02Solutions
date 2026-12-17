using AutoMapper;
//using AutoMapper.Execution;
using GymMangement.ViewModels.Members;
using GymMangement.ViewModels.MemberShips;
using GymMangement.ViewModels.Session;
using GymMangement.ViewModels.Trainers;


//using GymMangementG01.Entities.Enums;
using GymMangementG01.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Net.NetworkInformation;

namespace GymMangement.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            Mapmember();
            MemberShip();
            Trainer();
            Session();
        }

        //Automapper maps properties with matching names automatically
        private void Mapmember()
        {
            CreateMap<Member, MemberViewModel>().ReverseMap();

            CreateMap<Member, MemberViewModel>()
                 .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));




            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.MemberSubscriptions.Select(mp => mp.Plan.Name).FirstOrDefault()))
                .ForMember(d => d.MembershipStartDate,
                    o => o.MapFrom(s => s.MemberSubscriptions.Any()
                        ? s.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipEndDate,
                    o => o.MapFrom(s => s.MemberSubscriptions.Any()
                        ? s.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipStatus, o => o.Ignore());


            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address()
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }));

            //Get
            CreateMap<Member, UpdateMemberViewModel>()
               .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
               .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
               .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));

          // Post
            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {

                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdatedAt = DateTime.Now;
                });


        }


        private void MemberShip()
        {
            CreateMap<MemberShip, MemberShipViewModel>()
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name));




            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();

        }

        private void Trainer()
        {
            CreateMap<Trainer, TrainerListViewModel>()
                .ForMember(dest => dest.FullAddress, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dest => dest.FullAddress, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.HireDate.ToString("d MMM yyyy")));



            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City,
                }))
                .ForMember(dest => dest.HireDate, opt => opt.Ignore());


            //Post
            CreateMap<EditTrainerViewModel, Trainer>()
               .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
               {
                   BuildingNumber = src.BuildingNumber,
                   Street = src.Street,
                   City = src.City
               }))

               .ForMember(dest => dest.Name, opt => opt.Ignore())
               .ForMember(dest => dest.DateOfBirth, opt => opt.Ignore());
            // Get
            CreateMap<Trainer, EditTrainerViewModel>()
                  .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                  .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                  .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                  .ForMember(dest => dest.Name, opt => opt.Ignore());

        }


        private void Session()
        {
            CreateMap<Session, SessionListViewModel>()
               
                .ForMember(dest => dest.TrainerName,opt=>opt.MapFrom(ser=>ser.Trainer.Name))
                .ForMember(dest => dest.Status, opt => opt.Ignore());

            CreateMap<CreateSessionViewModel, Session>()
            .ForMember(dest => dest.Trainer, opt => opt.Ignore());



            CreateMap<Session, SessionDetailsViewModel>()
                .ForMember(dest => dest.TrainerName ,opt=>opt.MapFrom(ser=>ser.Trainer.Name))
                .ForMember(dest=>dest.Status, opt => opt.Ignore());

            //Get
            CreateMap<Session, EditSessionViewModel>();

            //Post
            CreateMap<EditSessionViewModel, Session>()
             .ForMember(dest => dest.Trainer, opt => opt.Ignore());
        }
    }
}
