using MediatR;

namespace SSO.Business.Accounts.Queries.GetAccountByUserId
{
    public class GetAccountByUserIdQuery : IRequest<AccountDto>
    {
        public string UserId { get; set; }
    }
}
