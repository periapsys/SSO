using MediatR;

namespace SSO.Business.Applications.Commands.RemoveApp
{
    public class RemoveAppCommand : IRequest<Unit>
    {
        public Guid ApplicationId { get; set; }
    }
}
