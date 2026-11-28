using MediatR;

namespace SSO.Business.Authentication.Queries.CheckResetPasswordToken
{
    public class CheckResetPasswordTokenQuery : IRequest<Unit>
    {
        public Guid Token { get; set; }
    }
}
