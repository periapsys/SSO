using MediatR;
using SSO.Infrastructure.LDAP.Models;

namespace SSO.Business.RealmIdpSettings.Queries.TestLdapSettings
{
    public class TestLdapSettingsQuery : LDAPSettings, IRequest<Unit>
    {
    }
}
