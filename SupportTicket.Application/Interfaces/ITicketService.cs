using SupportTicket.Application.DTOs.Ratings;
using SupportTicket.Application.DTOs.Replies;
using SupportTicket.Application.DTOs.Tickets;

namespace SupportTicket.Application.Interfaces;

public interface ITicketService
{
    Task<TicketDto> CreateAsync(CreateTicketRequest request, CancellationToken cancellationToken = default);
    Task<TicketDto> GetByIdAsync(Guid ticketId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TicketListDto>> GetMyTicketsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TicketListDto>> GetAssignedTicketsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TicketListDto>> GetHistoryAsync(CancellationToken cancellationToken = default);
    Task<TicketDto> CancelAsync(Guid ticketId, CancellationToken cancellationToken = default);
    Task<TicketDto> AcceptAsync(Guid ticketId, CancellationToken cancellationToken = default);
    Task<TicketDto> RejectAsync(Guid ticketId, CancellationToken cancellationToken = default);
    Task<TicketDto> UpdateStatusAsync(Guid ticketId, UpdateStatusRequest request, CancellationToken cancellationToken = default);
    Task<TicketDto> AssignAsync(Guid ticketId, AssignTicketRequest request, CancellationToken cancellationToken = default);
    Task<TicketDto> ReassignAsync(Guid ticketId, AssignTicketRequest request, CancellationToken cancellationToken = default);
    Task<TicketDto> ChangePriorityAsync(Guid ticketId, ChangePriorityRequest request, CancellationToken cancellationToken = default);
    Task<ReplyDto> ReplyAsync(Guid ticketId, CreateReplyRequest request, CancellationToken cancellationToken = default);
    Task<RatingDto> RateAsync(Guid ticketId, CreateRatingRequest request, CancellationToken cancellationToken = default);
}
