using AutoMapper;
using SSO.Domain.Models;
using SSO.Business.ApplicationRoles.Commands.CreateAppRole;

namespace SSO.Business.ApplicationRoles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateAppRoleCommand, ApplicationRole>()
                .IgnoreAllPropertiesWithAnInaccessibleSetter();

            CreateMap<ApplicationRole, AppRoleDto>()
                .ForMember(x => x.RoleId, from => from.MapFrom(x => x.Id))
                .IgnoreAllPropertiesWithAnInaccessibleSetter();
        }
    }
}
