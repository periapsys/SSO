using MediatR;

namespace SSO.Business.MailerSettings.Commands.RemoveMailerSettings
{
    public class RemoveMailerSettingsCommand : IRequest<Unit>
    {
        public Guid RealmId { get; set; }
    }
}
