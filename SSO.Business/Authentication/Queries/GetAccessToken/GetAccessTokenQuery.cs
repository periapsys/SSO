using MediatR;

namespace SSO.Business.Authentication.Queries.GetAccessToken
{
    public class GetAccessTokenQuery : IRequest<TokenDto>
    {
        public Guid RequestToken { get; set; }
    }
}
