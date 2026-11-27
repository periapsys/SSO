using MediatR;

namespace SSO.Business.Groups.Queries.GetGroupById
{
    public class GetGroupByIdQuery : IRequest<GroupDto>
    {
        public Guid GroupId { get; set; }
    }
}
