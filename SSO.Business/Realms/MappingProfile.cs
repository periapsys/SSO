using AutoMapper;
using SSO.Business.RealmIdpSettings;
using SSO.Domain.Models;

namespace SSO.Business.Realms
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Realm, RealmDto>()
                .ForMember(x => x.RealmIdpSettingsCollection, from => from.MapFrom(x => x.IdpSettingsCollection))
                .IgnoreAllPropertiesWithAnInaccessibleSetter();

            CreateMap<Domain.Models.RealmIdpSettings, RealmIdpSettingsDto>()
                .ForMember(x => x.Value, from => from.MapFrom<ValueResolver>())
                .IgnoreAllPropertiesWithAnInaccessibleSetter();
        }
    }
}
