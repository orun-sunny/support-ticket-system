using SupportTicket.Application.Common;
using SupportTicket.Application.DTOs.Ratings;
using SupportTicket.Application.DTOs.Replies;
using SupportTicket.Application.DTOs.Tickets;
using SupportTicket.Application.Interfaces;
using SupportTicket.Application.Interfaces.Repositories;
using SupportTicket.Domain.Entities;
using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.Services;

public class TicketService(
    ITicketRepository tickets,
    IUserRepository users,
    INotificationService notifications,
    IFileStorage fileStorage,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ITicketService
{
    public async Task<TicketDto> CreateAsync(CreateTicketRequest request, CancellationToken cancellationToken = default)
    {
        EnsureRole(UserRole.Customer);

        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Description))
        {
            throw new AppException("Title and description are required.");
        }

        var ticket = new Ticket
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Category = request.Category,
            Status = TicketStatus.Open,
            Priority = TicketPriority.Medium,
            CustomerId = currentUser.UserId
        };

        foreach (var file in request.Attachments)
        {
            var path = await fileStorage.SaveAsync(file, cancellationToken);
            ticket.Attachments.Add(new TicketAttachment
            {
                FileName = file.FileName,
                ContentType = file.ContentType,
                StoragePath = path,
                UploadedById = currentUser.UserId
            });
        }

        await tickets.AddAsync(ticket, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TicketDto.From(await LoadDetailsAsync(ticket.Id, cancellationToken));
    }

    public async Task<TicketDto> GetByIdAsync(Guid ticketId, CancellationToken cancellationToken = default)
    {
        var ticket = await LoadDetailsAsync(ticketId, cancellationToken);
        EnsureCanView(ticket);
        return TicketDto.From(ticket);
    }

    public async Task<IReadOnlyList<TicketListDto>> GetMyTicketsAsync(CancellationToken cancellationToken = default)
    {
        EnsureRole(UserRole.Customer);
        var items = await tickets.GetByCustomerAsync(currentUser.UserId, cancellationToken);
        return items.Select(TicketListDto.From).ToList();
    }

    public async Task<IReadOnlyList<TicketListDto>> GetAssignedTicketsAsync(CancellationToken cancellationToken = default)
    {
        EnsureRole(UserRole.SupportAgent);
        var items = await tickets.GetAssignedToAgentAsync(currentUser.UserId, cancellationToken);
        return items.Select(TicketListDto.From).ToList();
    }

    public async Task<IReadOnlyList<TicketListDto>> GetHistoryAsync(CancellationToken cancellationToken = default)
    {
        EnsureAuthenticated();

        IReadOnlyList<Ticket> items = currentUser.Role switch
        {
            UserRole.Customer => await tickets.GetByCustomerAsync(currentUser.UserId, cancellationToken),
            UserRole.SupportAgent => await tickets.GetHandledByAgentAsync(currentUser.UserId, cancellationToken),
            UserRole.Admin => await tickets.GetAllAsync(cancellationToken),
            _ => throw AppException.Forbidden("Unknown role.")
        };

        return items.Select(TicketListDto.From).ToList();
    }

    public async Task<TicketDto> CancelAsync(Guid ticketId, CancellationToken cancellationToken = default)
    {
        EnsureRole(UserRole.Customer);
        var ticket = await LoadDetailsAsync(ticketId, cancellationToken);

        if (ticket.CustomerId != currentUser.UserId)
        {
            throw AppException.Forbidden("You can only cancel your own tickets.");
        }

        if (ticket.Status is TicketStatus.Resolved or TicketStatus.Closed)
        {
            throw new AppException("Ticket can only be cancelled if it is not yet resolved.");
        }

        ticket.IsCancelled = true;
        ticket.Status = TicketStatus.Closed;
        ticket.UpdatedAt = DateTime.UtcNow;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return TicketDto.From(ticket);
    }

    public async Task<TicketDto> AcceptAsync(Guid ticketId, CancellationToken cancellationToken = default)
    {
        EnsureRole(UserRole.SupportAgent);
        var ticket = await LoadDetailsAsync(ticketId, cancellationToken);

        if (ticket.IsCancelled || ticket.Status is TicketStatus.Resolved or TicketStatus.Closed)
        {
            throw new AppException("This ticket cannot be accepted.");
        }

        if (ticket.AssignedAgentId is not null && ticket.AssignedAgentId != currentUser.UserId)
        {
            throw AppException.Forbidden("This ticket is assigned to another agent.");
        }

        ticket.AssignedAgentId = currentUser.UserId;
        ticket.Status = TicketStatus.InProgress;
        ticket.UpdatedAt = DateTime.UtcNow;

        await notifications.NotifyAsync(
            ticket.CustomerId,
            "Ticket accepted",
            "A support agent accepted your ticket.",
            ticket.Id,
            cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return TicketDto.From(await LoadDetailsAsync(ticket.Id, cancellationToken));
    }

    public async Task<TicketDto> RejectAsync(Guid ticketId, CancellationToken cancellationToken = default)
    {
        EnsureRole(UserRole.SupportAgent);
        var ticket = await LoadDetailsAsync(ticketId, cancellationToken);

        if (ticket.AssignedAgentId != currentUser.UserId && ticket.AssignedAgentId is not null)
        {
            throw AppException.Forbidden("You can only reject tickets assigned to you.");
        }

        if (ticket.Status is TicketStatus.Resolved or TicketStatus.Closed)
        {
            throw new AppException("This ticket cannot be rejected.");
        }

        ticket.AssignedAgentId = null;
        ticket.Status = TicketStatus.Open;
        ticket.UpdatedAt = DateTime.UtcNow;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return TicketDto.From(await LoadDetailsAsync(ticket.Id, cancellationToken));
    }

    public async Task<TicketDto> UpdateStatusAsync(Guid ticketId, UpdateStatusRequest request, CancellationToken cancellationToken = default)
    {
        EnsureRole(UserRole.SupportAgent);
        var ticket = await LoadDetailsAsync(ticketId, cancellationToken);

        if (ticket.AssignedAgentId != currentUser.UserId)
        {
            throw AppException.Forbidden("You can only update tickets assigned to you.");
        }

        var previous = ticket.Status;
        ticket.Status = request.Status;
        ticket.UpdatedAt = DateTime.UtcNow;

        if (previous != request.Status)
        {
            await notifications.NotifyAsync(
                ticket.CustomerId,
                "Ticket status updated",
                $"Your ticket status is now {request.Status}.",
                ticket.Id,
                cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return TicketDto.From(ticket);
    }

    public async Task<TicketDto> AssignAsync(Guid ticketId, AssignTicketRequest request, CancellationToken cancellationToken = default)
    {
        EnsureRole(UserRole.Admin);
        return await AssignToAgentAsync(ticketId, request.AgentId, cancellationToken);
    }

    public async Task<TicketDto> ReassignAsync(Guid ticketId, AssignTicketRequest request, CancellationToken cancellationToken = default)
    {
        EnsureRole(UserRole.SupportAgent);
        var ticket = await LoadDetailsAsync(ticketId, cancellationToken);

        if (ticket.AssignedAgentId != currentUser.UserId)
        {
            throw AppException.Forbidden("You can only reassign tickets assigned to you.");
        }

        return await AssignToAgentAsync(ticketId, request.AgentId, cancellationToken);
    }

    public async Task<TicketDto> ChangePriorityAsync(Guid ticketId, ChangePriorityRequest request, CancellationToken cancellationToken = default)
    {
        if (currentUser.Role is not UserRole.SupportAgent and not UserRole.Admin)
        {
            throw AppException.Forbidden("Only a support agent or admin can change priority.");
        }

        var ticket = await LoadDetailsAsync(ticketId, cancellationToken);

        if (currentUser.Role == UserRole.SupportAgent &&
            ticket.AssignedAgentId != currentUser.UserId)
        {
            throw AppException.Forbidden("You can only change priority on tickets assigned to you.");
        }

        ticket.Priority = request.Priority;
        ticket.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return TicketDto.From(ticket);
    }

    public async Task<ReplyDto> ReplyAsync(Guid ticketId, CreateReplyRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthenticated();

        if (string.IsNullOrWhiteSpace(request.Message))
        {
            throw new AppException("Reply message is required.");
        }

        var ticket = await LoadDetailsAsync(ticketId, cancellationToken);
        EnsureCanView(ticket);

        if (currentUser.Role == UserRole.SupportAgent && ticket.AssignedAgentId != currentUser.UserId)
        {
            throw AppException.Forbidden("You can only reply to tickets assigned to you.");
        }

        var reply = new TicketReply
        {
            TicketId = ticket.Id,
            AuthorId = currentUser.UserId,
            Message = request.Message.Trim()
        };

        ticket.Replies.Add(reply);
        ticket.UpdatedAt = DateTime.UtcNow;

        if (currentUser.Role == UserRole.SupportAgent)
        {
            await notifications.NotifyAsync(
                ticket.CustomerId,
                "New reply on your ticket",
                "A support agent replied to your ticket.",
                ticket.Id,
                cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ReplyDto.From(reply);
    }

    public async Task<RatingDto> RateAsync(Guid ticketId, CreateRatingRequest request, CancellationToken cancellationToken = default)
    {
        EnsureRole(UserRole.Customer);

        if (request.Score is < 1 or > 5)
        {
            throw new AppException("Rating score must be between 1 and 5.");
        }

        var ticket = await LoadDetailsAsync(ticketId, cancellationToken);

        if (ticket.CustomerId != currentUser.UserId)
        {
            throw AppException.Forbidden("You can only rate your own tickets.");
        }

        if (ticket.Status != TicketStatus.Resolved)
        {
            throw new AppException("You can rate a ticket only after it is resolved.");
        }

        if (ticket.Rating is not null)
        {
            throw AppException.Conflict("This ticket has already been rated.");
        }

        var rating = new TicketRating
        {
            TicketId = ticket.Id,
            CustomerId = currentUser.UserId,
            Score = request.Score,
            Comment = request.Comment?.Trim()
        };

        ticket.Rating = rating;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return RatingDto.From(rating);
    }

    private async Task<TicketDto> AssignToAgentAsync(Guid ticketId, Guid agentId, CancellationToken cancellationToken)
    {
        if (!await users.ExistsWithRoleAsync(agentId, UserRole.SupportAgent, cancellationToken))
        {
            throw AppException.NotFound("Support agent not found.");
        }

        var ticket = await LoadDetailsAsync(ticketId, cancellationToken);

        if (ticket.IsCancelled || ticket.Status == TicketStatus.Closed)
        {
            throw new AppException("This ticket cannot be assigned.");
        }

        ticket.AssignedAgentId = agentId;
        if (ticket.Status == TicketStatus.Open)
        {
            ticket.Status = TicketStatus.InProgress;
        }

        ticket.UpdatedAt = DateTime.UtcNow;

        await notifications.NotifyAsync(
            agentId,
            "Ticket assigned",
            "A ticket has been assigned to you.",
            ticket.Id,
            cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return TicketDto.From(await LoadDetailsAsync(ticket.Id, cancellationToken));
    }

    private async Task<Ticket> LoadDetailsAsync(Guid ticketId, CancellationToken cancellationToken)
    {
        return await tickets.GetByIdWithDetailsAsync(ticketId, cancellationToken)
            ?? throw AppException.NotFound("Ticket not found.");
    }

    private void EnsureCanView(Ticket ticket)
    {
        EnsureAuthenticated();

        var allowed = currentUser.Role switch
        {
            UserRole.Admin => true,
            UserRole.Customer => ticket.CustomerId == currentUser.UserId,
            UserRole.SupportAgent => ticket.AssignedAgentId == currentUser.UserId,
            _ => false
        };

        if (!allowed)
        {
            throw AppException.Forbidden("You cannot view this ticket.");
        }
    }

    private void EnsureRole(UserRole role)
    {
        EnsureAuthenticated();
        if (currentUser.Role != role)
        {
            throw AppException.Forbidden($"Only a {role} can perform this action.");
        }
    }

    private void EnsureAuthenticated()
    {
        if (!currentUser.IsAuthenticated)
        {
            throw AppException.Unauthorized("Not authenticated.");
        }
    }
}
