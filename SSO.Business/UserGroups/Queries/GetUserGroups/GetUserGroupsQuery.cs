using MediatR;
using SSO.Business.Groups;

namespace SSO.Business.UserGroups.Queries.GetUserGroups
{
    public class GetUserGroupsQuery : IRequest<IEnumerable<GroupDto>>
    {
        public Guid UserId { get; set; }

        public Guid RealmId { get; set; }
    }
}
