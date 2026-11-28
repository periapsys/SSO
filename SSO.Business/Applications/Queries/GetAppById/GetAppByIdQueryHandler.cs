using AutoMapper;
using MediatR;
using SSO.Domain.Management.Interfaces;

namespace SSO.Business.Applications.Queries.GetAppById
{
    public class GetAppByIdQueryHandler : IRequestHandler<GetAppByIdQuery, ApplicationDetailDto>
    {
        readonly IApplicationRepository _applicationRepository;
        readonly IMapper _mapper;

        public GetAppByIdQueryHandler(IApplicationRepository applicationRepository, IMapper mapper)
        {
            _applicationRepository = applicationRepository;
            _mapper = mapper;
        }

        public async Task<ApplicationDetailDto> Handle(GetAppByIdQuery request, CancellationToken cancellationToken)
        {
            var res = await _applicationRepository.FindOne(x => x.ApplicationId == request.AppId);

            if (res is null)
                throw new ArgumentNullException();

            return _mapper.Map<ApplicationDetailDto>(res);
        }
    }
}
