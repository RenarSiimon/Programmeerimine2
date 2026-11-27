using KooliProjekt.Application.Features.Public.Commands;
using KooliProjekt.Application.Features.Public.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.WebAPI.Controllers
{
    [Route("api/public")]
    public class PublicController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public PublicController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterUserCommand command, CancellationToken cancellationToken)
        {
            return Result(await _mediator.Send(command, cancellationToken));
        }

        [HttpGet("tournaments")]
        public async Task<IActionResult> Tournaments(CancellationToken cancellationToken)
        {
            return Result(await _mediator.Send(new GetAvailableTournamentsQuery(), cancellationToken));
        }

        [HttpGet("games")]
        public async Task<IActionResult> Games(CancellationToken cancellationToken)
        {
            return Result(await _mediator.Send(new GetPublicGamesQuery(), cancellationToken));
        }

        [HttpGet("teams")]
        public async Task<IActionResult> Teams(CancellationToken cancellationToken)
        {
            return Result(await _mediator.Send(new GetPublicTeamsQuery(), cancellationToken));
        }

        [HttpGet("scoreboard")]
        public async Task<IActionResult> Scoreboard(CancellationToken cancellationToken)
        {
            return Result(await _mediator.Send(new GetPublicScoreboardQuery(), cancellationToken));
        }

        [HttpGet("me")]
        public async Task<IActionResult> Profile(CancellationToken cancellationToken)
        {
            return Result(await _mediator.Send(new GetMyProfileQuery(), cancellationToken));
        }

        [HttpPut("me")]
        public async Task<IActionResult> UpdateProfile(UpdateMyProfileCommand command, CancellationToken cancellationToken)
        {
            return Result(await _mediator.Send(command, cancellationToken));
        }

        [HttpGet("me/predictions")]
        public async Task<IActionResult> PredictionHistory(CancellationToken cancellationToken)
        {
            return Result(await _mediator.Send(new GetMyPredictionHistoryQuery(), cancellationToken));
        }

        [HttpGet("me/predictions/stats")]
        public async Task<IActionResult> PredictionStats(CancellationToken cancellationToken)
        {
            return Result(await _mediator.Send(new GetMyPredictionStatsQuery(), cancellationToken));
        }

        [HttpPost("me/predictions")]
        public async Task<IActionResult> SubmitPrediction(SubmitPredictionCommand command, CancellationToken cancellationToken)
        {
            return Result(await _mediator.Send(command, cancellationToken));
        }

        [HttpDelete("me/predictions/{id}")]
        public async Task<IActionResult> DeletePrediction(int id, CancellationToken cancellationToken)
        {
            return Result(await _mediator.Send(new DeleteMyPredictionCommand { Id = id }, cancellationToken));
        }
    }
}
