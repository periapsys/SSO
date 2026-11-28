using MediatR;

namespace SSO.Business.Applications.Queries.GetApplications
{
    public class GetApplicationsQuery : IRequest<IQueryable<ApplicationDto>>
    {
        public Guid RealmId { get; set; }
    }
}
