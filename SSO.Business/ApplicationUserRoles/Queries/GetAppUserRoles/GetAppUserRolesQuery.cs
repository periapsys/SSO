using MediatR;
using SSO.Business.ApplicationRoles;

namespace SSO.Business.ApplicationUserRoles.Queries.GetAppUserRoles
{
    public class GetAppUserRolesQuery : AppUserIdDto, IRequest<IEnumerable<AppRoleDto>>
    {
    }
}
