using AutoMapper;
using MediatR;

namespace SSO.Business.Groups.Queries.GetGroups
{
    public class GetGroupsQueryHandler : IRequestHandler<GetGroupsQuery, IQueryable<GroupDto>>
    {
        readonly RepositoryFactory _groupRepoFactory;
        readonly IMapper _mapper;

        public GetGroupsQueryHandler(RepositoryFactory groupRepoFactory, IMapper mapper)
        {
            _groupRepoFactory = groupRepoFactory;
            _mapper = mapper;
        }

        public async Task<IQueryable<GroupDto>> Handle(GetGroupsQuery request, CancellationToken cancellationToken)
        {
            var groupRepo = await _groupRepoFactory.GetRepository();

            var res = await groupRepo.Find(x => x.RealmId == request.RealmId);

            return _mapper.ProjectTo<GroupDto>(res);
        }
    }
}
