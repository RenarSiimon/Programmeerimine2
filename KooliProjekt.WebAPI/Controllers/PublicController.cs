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
        public async Task<IActionResult> Tournaments([FromQuery] GetAvailableTournamentsQuery query, CancellationToken cancellationToken)
        {
            return Result(await _mediator.Send(query, cancellationToken));
        }

        [HttpGet("games")]
        public async Task<IActionResult> Games([FromQuery] GetPublicGamesQuery query, CancellationToken cancellationToken)
        {
            return Result(await _mediator.Send(query, cancellationToken));
        }

        [HttpGet("teams")]
        public async Task<IActionResult> Teams([FromQuery] GetPublicTeamsQuery query, CancellationToken cancellationToken)
        {
            return Result(await _mediator.Send(query, cancellationToken));
        }

        [HttpGet("scoreboard")]
        public async Task<IActionResult> Scoreboard([FromQuery] GetPublicScoreboardQuery query, CancellationToken cancellationToken)
        {
            return Result(await _mediator.Send(query, cancellationToken));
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
        public async Task<IActionResult> PredictionHistory([FromQuery] GetMyPredictionHistoryQuery query, CancellationToken cancellationToken)
        {
            return Result(await _mediator.Send(query, cancellationToken));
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
