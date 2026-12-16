using Kanban.Application.Activities;
using Kanban.Application.Activities.ListActivities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.Controllers;

[ApiController]
[Route("boards/{boardId:guid}/activities")]
public sealed class ActivitiesController(IMediator mediator) : ControllerBase
{
    /// <param name="before">Id của dòng cuối trang trước, bỏ trống để lấy trang đầu.</param>
    [HttpGet]
    [ProducesResponseType<ActivityPageDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> List(
        Guid boardId, [FromQuery] long? before, CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new ListActivitiesQuery(boardId, before), cancellationToken));
}
