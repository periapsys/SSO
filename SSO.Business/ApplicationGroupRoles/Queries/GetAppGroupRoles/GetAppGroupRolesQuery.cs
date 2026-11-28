using MediatR;
using SSO.Business.ApplicationRoles;

namespace SSO.Business.ApplicationGroupRoles.Queries.GetAppGroupRoles
{
    public class GetAppGroupRolesQuery : AppGroupIdDto, IRequest<IEnumerable<AppRoleDto>>
    {
    }
}
