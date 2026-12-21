using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportTicket.API.Contracts;
using SupportTicket.Application.DTOs.Common;
using SupportTicket.Application.DTOs.Ratings;
using SupportTicket.Application.DTOs.Replies;
using SupportTicket.Application.DTOs.Tickets;
using SupportTicket.Application.Interfaces;
using SupportTicket.Domain.Enums;

namespace SupportTicket.API.Controllers;

[ApiController]
[Authorize]
[Route("api/tickets")]
public class TicketsController(ITicketService tickets) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Customer))]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<TicketDto>> Create([FromForm] CreateTicketForm form, CancellationToken cancellationToken)
    {
        var request = new CreateTicketRequest
        {
            Title = form.Title,
            Description = form.Description,
            Category = form.Category,
            Attachments = form.Attachments?.Select(file => new FileUploadDto
            {
                FileName = file.FileName,
                ContentType = file.ContentType,
                Content = file.OpenReadStream()
            }).ToList() ?? []
        };

        var created = await tickets.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { ticketId = created.Id }, created);
    }

    [HttpGet("{ticketId:guid}")]
    public async Task<ActionResult<TicketDto>> GetById(Guid ticketId, CancellationToken cancellationToken)
        => Ok(await tickets.GetByIdAsync(ticketId, cancellationToken));

    [HttpGet("mine")]
    [Authorize(Roles = nameof(UserRole.Customer))]
    public async Task<ActionResult<IReadOnlyList<TicketListDto>>> Mine(CancellationToken cancellationToken)
        => Ok(await tickets.GetMyTicketsAsync(cancellationToken));

    [HttpGet("assigned")]
    [Authorize(Roles = nameof(UserRole.SupportAgent))]
    public async Task<ActionResult<IReadOnlyList<TicketListDto>>> Assigned(CancellationToken cancellationToken)
        => Ok(await tickets.GetAssignedTicketsAsync(cancellationToken));

    [HttpGet("history")]
    public async Task<ActionResult<IReadOnlyList<TicketListDto>>> History(CancellationToken cancellationToken)
        => Ok(await tickets.GetHistoryAsync(cancellationToken));

    [HttpPost("{ticketId:guid}/cancel")]
    [Authorize(Roles = nameof(UserRole.Customer))]
    public async Task<ActionResult<TicketDto>> Cancel(Guid ticketId, CancellationToken cancellationToken)
        => Ok(await tickets.CancelAsync(ticketId, cancellationToken));

    [HttpPost("{ticketId:guid}/accept")]
    [Authorize(Roles = nameof(UserRole.SupportAgent))]
    public async Task<ActionResult<TicketDto>> Accept(Guid ticketId, CancellationToken cancellationToken)
        => Ok(await tickets.AcceptAsync(ticketId, cancellationToken));

    [HttpPost("{ticketId:guid}/reject")]
    [Authorize(Roles = nameof(UserRole.SupportAgent))]
    public async Task<ActionResult<TicketDto>> Reject(Guid ticketId, CancellationToken cancellationToken)
        => Ok(await tickets.RejectAsync(ticketId, cancellationToken));

    [HttpPut("{ticketId:guid}/status")]
    [Authorize(Roles = nameof(UserRole.SupportAgent))]
    public async Task<ActionResult<TicketDto>> UpdateStatus(Guid ticketId, UpdateStatusRequest request, CancellationToken cancellationToken)
        => Ok(await tickets.UpdateStatusAsync(ticketId, request, cancellationToken));

    [HttpPut("{ticketId:guid}/assign")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<ActionResult<TicketDto>> Assign(Guid ticketId, AssignTicketRequest request, CancellationToken cancellationToken)
        => Ok(await tickets.AssignAsync(ticketId, request, cancellationToken));

    [HttpPut("{ticketId:guid}/reassign")]
    [Authorize(Roles = nameof(UserRole.SupportAgent))]
    public async Task<ActionResult<TicketDto>> Reassign(Guid ticketId, AssignTicketRequest request, CancellationToken cancellationToken)
        => Ok(await tickets.ReassignAsync(ticketId, request, cancellationToken));

    [HttpPut("{ticketId:guid}/priority")]
    [Authorize(Roles = $"{nameof(UserRole.SupportAgent)},{nameof(UserRole.Admin)}")]
    public async Task<ActionResult<TicketDto>> ChangePriority(Guid ticketId, ChangePriorityRequest request, CancellationToken cancellationToken)
        => Ok(await tickets.ChangePriorityAsync(ticketId, request, cancellationToken));

    [HttpPost("{ticketId:guid}/replies")]
    public async Task<ActionResult<ReplyDto>> Reply(Guid ticketId, CreateReplyRequest request, CancellationToken cancellationToken)
        => Ok(await tickets.ReplyAsync(ticketId, request, cancellationToken));

    [HttpPost("{ticketId:guid}/rating")]
    [Authorize(Roles = nameof(UserRole.Customer))]
    public async Task<ActionResult<RatingDto>> Rate(Guid ticketId, CreateRatingRequest request, CancellationToken cancellationToken)
        => Ok(await tickets.RateAsync(ticketId, request, cancellationToken));
}
