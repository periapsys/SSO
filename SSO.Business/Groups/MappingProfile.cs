using AutoMapper;
using SSO.Business.Groups.Commands.CreateGroup;
using SSO.Business.Groups.Commands.UpdateGroup;
using SSO.Domain.Models;

namespace SSO.Business.Groups
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Group, GroupDto>()
                .IgnoreAllSourcePropertiesWithAnInaccessibleSetter();

            CreateMap<CreateGroupCommand, Group>()
                .ForMember(x => x.GroupId, from => from.MapFrom(x => Guid.NewGuid()))
                .IgnoreAllSourcePropertiesWithAnInaccessibleSetter();

            CreateMap<UpdateGroupCommand, Group>()
                .IgnoreAllSourcePropertiesWithAnInaccessibleSetter();
        }
    }
}
