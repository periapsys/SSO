using MediatR;
using SSO.Domain.Management.Interfaces;

namespace SSO.Business.ApplicationGroups.Commands.RemoveAppGroup
{
    public class RemoveAppGroupCommandHandler : IRequestHandler<RemoveAppGroupCommand, Unit>
    {
        readonly IGroupRoleRepository _groupRoleRepository;

        public RemoveAppGroupCommandHandler(IGroupRoleRepository groupRoleRepository)
        {
            _groupRoleRepository = groupRoleRepository;
        }

        public async Task<Unit> Handle(RemoveAppGroupCommand request, CancellationToken cancellationToken)
        {
            await _groupRoleRepository.RemoveGroup(request.GroupId, request.ApplicationId);

            return new Unit();
        }
    }
}
