using MediatR;

namespace SSO.Business.MailerSettings.Queries.GetMailerSettings
{
    public class GetMailerSettingsQuery : IRequest<object?>
    {
        public Guid RealmId { get; set; }
    }
}
