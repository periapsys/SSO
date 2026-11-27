using AutoMapper;
using SSO.Business.ApplicationPermissions.Commands.CreateAppPermission;
using SSO.Domain.Models;

namespace SSO.Business.ApplicationPermissions
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateAppPermissionCommand, ApplicationPermission>()
                .IgnoreAllPropertiesWithAnInaccessibleSetter();

            CreateMap<ApplicationPermission, AppPermissionDto>()
                .IgnoreAllPropertiesWithAnInaccessibleSetter();
        }
    }
}
