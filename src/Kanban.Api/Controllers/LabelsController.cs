using Kanban.Application.Labels;
using Kanban.Application.Labels.CreateLabel;
using Kanban.Application.Labels.DeleteLabel;
using Kanban.Application.Labels.UpdateLabel;
using Kanban.Domain.Boards;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.Controllers;

/// <summary>Không có endpoint đọc riêng: danh sách label đi kèm khi lấy board.</summary>
[ApiController]
[Route("boards/{boardId:guid}/labels")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
public sealed class LabelsController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<LabelDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        Guid boardId, LabelRequest request, CancellationToken cancellationToken)
    {
        var label = await mediator.Send(
            new CreateLabelCommand(boardId, request.Name, request.Color), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, label);
    }

    [HttpPut("{labelId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(
        Guid boardId, Guid labelId, LabelRequest request, CancellationToken cancellationToken)
    {
        await mediator.Send(
            new UpdateLabelCommand(boardId, labelId, request.Name, request.Color), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{labelId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid boardId, Guid labelId, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteLabelCommand(boardId, labelId), cancellationToken);
        return NoContent();
    }
}

public sealed record LabelRequest(string Name, LabelColor Color);
