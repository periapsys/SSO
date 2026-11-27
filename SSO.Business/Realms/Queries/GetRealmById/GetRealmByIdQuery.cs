using MediatR;

namespace SSO.Business.Realms.Queries.GetRealmById
{
    public class GetRealmByIdQuery : IRequest<RealmDto>
    {
        public Guid RealmId { get; set; }
    }
}
