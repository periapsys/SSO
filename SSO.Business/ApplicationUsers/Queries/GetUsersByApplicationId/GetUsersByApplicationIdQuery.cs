using MediatR;
using SSO.Business.Users;

namespace SSO.Business.ApplicationUsers.Queries.GetUsersByApplicationId
{
    public class GetUsersByApplicationIdQuery : IRequest<IQueryable<UserDto>>
    {
        public Guid ApplicationId { get; set; }
    }
}
