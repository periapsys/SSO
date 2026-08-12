using MediatR;
using Microsoft.Extensions.Caching.Memory;
using SSO.Business.Captchas.Queries;

namespace SSO.Business.Captchas.Handlers
{
    public class GetCaptchaQueryHandler : IRequestHandler<GetCaptchaQuery, GetCaptchaResult>
    {
        readonly IMemoryCache _cache;

        public GetCaptchaQueryHandler(IMemoryCache cache)
        {
            _cache = cache;
        }

        public async Task<GetCaptchaResult> Handle(GetCaptchaQuery request, CancellationToken cancellationToken)
        {
            Span<char> chars = stackalloc char[6];
            ReadOnlySpan<char> alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

            for (var i = 0; i < chars.Length; i++)
            {
                chars[i] = alphabet[Random.Shared.Next(alphabet.Length)];
            }

            var text = new string(chars);
            var id = request.Id ?? Guid.NewGuid().ToString();

            _cache.Set($"captcha:{id}", text, TimeSpan.FromMinutes(5));

            var svg = $"""
            <svg xmlns="http://www.w3.org/2000/svg" width="120" height="40">
              <defs>
                <filter id="d">
                  <feTurbulence baseFrequency=".06" seed="10"/>
                  <feDisplacementMap in="SourceGraphic" scale="5.5"/>
                </filter>
              </defs>

              <rect width="100%" height="100%" fill="#f3f3f3"/>

              <text x="15" y="28"
                    font-size="24"
                    font-family="monospace"
                    fill="#333"
                    filter="url(#d)">
                {text}
              </text>
            </svg>
            """;

            return new GetCaptchaResult(id.ToString(), $"data:image/svg+xml;base64,{Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(svg))}");
        }
    }
}
