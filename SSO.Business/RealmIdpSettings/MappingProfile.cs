using AutoMapper;
using SSO.Business.RealmIdpSettings.Queries.TestLdapSettings;
using SSO.Infrastructure.LDAP.Models;

namespace SSO.Business.RealmIdpSettings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<LDAPSettings, TestLdapSettingsQuery>()
                .IgnoreAllPropertiesWithAnInaccessibleSetter()
                .ReverseMap();
        }
    }
}
