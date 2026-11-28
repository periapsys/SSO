using MediatR;
using SSO.Business.Users.Commands.UpdateUser;

namespace SSO.Business.Users.Commands.CopyUser
{
    public class CopyUserCommand : UpdateUserCommand, IRequest<UserDto>
    {        
    }
}
