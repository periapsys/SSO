using MediatR;

namespace SSO.Business.Captchas.Queries.GetCaptcha
{
    public class GetCaptchaQuery : IRequest<GetCaptchaResult>
    {
        public string? Id { get; set; }
    }
}
