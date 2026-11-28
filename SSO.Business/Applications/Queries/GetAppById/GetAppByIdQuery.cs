using MediatR;

namespace SSO.Business.Applications.Queries.GetAppById
{
    public class GetAppByIdQuery : IRequest<ApplicationDetailDto>
    {
        public Guid AppId { get; set; }
    }
}
