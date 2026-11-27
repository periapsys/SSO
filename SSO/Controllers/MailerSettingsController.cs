using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSO.Business.MailerSettings.Commands.ModifyMailerSettings;
using SSO.Business.MailerSettings.Commands.RemoveMailerSettings;
using SSO.Business.MailerSettings.Queries.GetMailerSettings;
using SSO.Business.MailerSettings.Queries.TestMailerSettings;

namespace SSO.Controllers
{
    [ApiExplorerSettings(GroupName = "System")]
    [Route("api/realm/mailer")]
    [ApiController]
    [Authorize(Policy = "RealmAccessPolicy")]
    public class MailerSettingsController : ControllerBase
    {
        readonly IMediator _mediator;

        public MailerSettingsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Creates or updates Mailer settings
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> CreateOrUpdate([FromBody] ModifyMailerSettingsCommand param)
        {
            param.RealmId = new Guid(User.Claims.First(x => x.Type == "realm").Value);

            await _mediator.Send(param);

            return Ok();
        }

        /// <summary>
        /// Gets Mailer settings
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var query = new GetMailerSettingsQuery
            {
                RealmId = new Guid(User.Claims.First(x => x.Type == "realm").Value)
            };

            var res = await _mediator.Send(query);

            return Ok(res);
        }

        /// <summary>
        /// Tests Mailer settings by sending a test email to the specified email address
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost("test")]
        public async Task<IActionResult> Test([FromBody] TestMailerSettingsQuery param)
        {
            await _mediator.Send(param);

            return Ok();
        }

        /// <summary>
        /// Removes Mailer settings
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        public async Task<IActionResult> Remove()
        {
            var cmd = new RemoveMailerSettingsCommand
            {
                RealmId = new Guid(User.Claims.First(x => x.Type == "realm").Value)
            };

            await _mediator.Send(cmd);

            return Ok();
        }
    }
}
