using BlastManagement.Api.Contracts.Requests;
using BlastManagement.Application.Commands.AddHole;
using BlastManagement.Application.Commands.ChargeHole;
using BlastManagement.Application.Commands.CreateBlast;
using BlastManagement.Application.Commands.FireBlast;
using BlastManagement.Application.Queries.GetBlast;
using BlastManagement.Application.Queries.GetBlastHistory;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace BlastManagement.Api.Controllers;

[ApiController]
[Route("blasts")]
public sealed class BlastsController : ControllerBase
{
    /// <summary>
    /// Creates a new blast.
    /// </summary>
    /// <returns>The created blast ID</returns>
    /// <response code="201">Blast created successfully</response>
    /// <response code="400">Invalid data</response>
    /// <response code="500">Internal server error</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult CreateBlast(
        [FromBody] CreateBlastCommand command,
        [FromServices] CreateBlastHandler handler)
    {
        var blastId = handler.Handle(command);

        return CreatedAtAction(
            nameof(GetBlast),
            new { blastId },
            new { blastId });
    }

    /// <summary>
    /// Adds a hole to a blast.
    /// </summary>
    /// <param name="blastId">The blast ID</param>
    /// <param name="request">The hole data</param>
    /// <response code="204">Hole added successfully</response>
    /// <response code="400">Invalid data</response>
    /// <response code="404">Blast not found</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("{blastId:guid}/holes")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult AddHole( 
        Guid blastId,
        [FromBody] AddHoleRequest request,
        [FromServices] AddHoleHandler handler)
    {
        var command = new AddHoleCommand(
            blastId,
            request.Name,
            request.Position,
            request.Direction,
            request.Inclination);

        var holeId = handler.Handle(command);

        return Created(string.Empty, new { holeId });
    }

    /// <summary>
    /// Charges a hole with explosives.
    /// </summary>
    /// <param name="blastId">The blast ID</param>
    /// <param name="holeId">The hole ID</param>
    /// <response code="204">Hole charged successfully</response>
    /// <response code="400">Invalid state for charging</response>
    /// <response code="404">Blast or hole not found</response>
    /// <response code="500">Internal server error</response>
    [HttpPut("{blastId:guid}/holes/{holeId:guid}/charge")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult ChargeHole(
        Guid blastId,
        Guid holeId,
        [FromServices] ChargeHoleHandler handler)
    {
        handler.Handle(new ChargeHoleCommand(blastId, holeId));

        return NoContent();
    }

    /// <summary>
    /// Fires a blast.
    /// </summary>
    /// <param name="blastId">The blast ID</param>
    /// <response code="204">Blast fired successfully</response>
    /// <response code="400">Invalid state for firing</response>
    /// <response code="404">Blast not found</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("{blastId:guid}/fire")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult FireBlast(
        Guid blastId,
        [FromServices] FireBlastHandler handler)
    {
        handler.Handle(new FireBlastCommand(blastId));

        return NoContent();
    }

    /// <summary>
    /// Retrieves blast details.
    /// </summary>
    /// <param name="blastId">The blast ID</param>
    /// <returns>The blast details</returns>
    /// <response code="200">Blast found</response>
    /// <response code="404">Blast not found</response>
    /// <response code="500">Internal server error</response>
    [HttpGet("{blastId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetBlast(
        Guid blastId,
        [FromServices] GetBlastHandler handler)
    {
        var result = handler.Handle(new GetBlastQuery(blastId));

        return Ok(result);
    }

    /// <summary>
    /// Retrieves the event history of a blast.
    /// </summary>
    /// <param name="blastId">The blast ID</param>
    /// <returns>The blast event history</returns>
    /// <response code="200">History found</response>
    /// <response code="404">Blast not found</response>
    /// <response code="500">Internal server error</response>
    [HttpGet("{blastId:guid}/history")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetBlastHistory(
        Guid blastId,
        [FromServices] GetBlastHistoryHandler handler)
    {
        var result = handler.Handle(new GetBlastHistoryQuery(blastId));

        return Ok(result);
    }
}