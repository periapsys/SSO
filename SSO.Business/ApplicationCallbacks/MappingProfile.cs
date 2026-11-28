using AutoMapper;
using SSO.Business.ApplicationCallbacks.Commands.CreateAppCallback;
using SSO.Domain.Models;

namespace SSO.Business.ApplicationCallbacks
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateAppCallbackCommand, ApplicationCallback>()
                .IgnoreAllPropertiesWithAnInaccessibleSetter();

            CreateMap<ApplicationCallback, AppCallbackDto>()
                .IgnoreAllPropertiesWithAnInaccessibleSetter();
        }
    }
}
