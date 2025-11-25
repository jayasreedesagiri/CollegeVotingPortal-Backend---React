using AutoMapper;
using College_Voting_Portal.Models;
using College_Voting_Portal.DTOs;

namespace College_Voting_Portal.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>();
            CreateMap<CreateUserDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());

            CreateMap<Student, StudentDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User!.UserName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User!.Email));
            CreateMap<CreateStudentDto, Student>();

            CreateMap<Election, ElectionDto>()
                .ForMember(dest => dest.AdminUserName, opt => opt.MapFrom(src => src.AdminUser!.UserName));
            CreateMap<CreateElectionDto, Election>();

            CreateMap<Candidate, CandidateDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student!.User!.UserName))
                .ForMember(dest => dest.CollegeId, opt => opt.MapFrom(src => src.Student!.CollegeId))
                .ForMember(dest => dest.ElectionTitle, opt => opt.MapFrom(src => src.Election!.Title))
                .ForMember(dest => dest.Position, opt => opt.MapFrom(src => src.Election!.Position));
            CreateMap<CreateCandidateDto, Candidate>();

            CreateMap<Vote, VoteDto>()
                .ForMember(dest => dest.ElectionTitle, opt => opt.MapFrom(src => src.Election!.Title))
                .ForMember(dest => dest.CandidateName, opt => opt.MapFrom(src => src.Candidate!.Student!.User!.UserName))
                .ForMember(dest => dest.VoterName, opt => opt.MapFrom(src => src.Student!.User!.UserName));
            CreateMap<CreateVoteDto, Vote>();
        }
    }
}