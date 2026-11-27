using MediatR;
using SSO.Business.Applications;

namespace SSO.Business.UserApplications.Queries.GetUserApps
{
    public class GetUserAppsQuery : IRequest<IEnumerable<ApplicationDto>>
    {
        public Guid UserId { get; set; }

        public Guid RealmId { get; set; }
    }
}
