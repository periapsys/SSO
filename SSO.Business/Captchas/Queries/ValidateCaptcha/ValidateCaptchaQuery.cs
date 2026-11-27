using MediatR;

namespace SSO.Business.Captchas.Queries.ValidateCaptcha
{
    public class ValidateCaptchaQuery : IRequest<Unit>
    {
        public CaptchaRequest Captcha { get; set; }
    }
}
