using MiniHelpdesk.Models;

namespace MiniHelpdesk.Repositories;

public interface ITicketRepository
{
    Task<List<Ticket>> GetAllAsync();

    Task<Ticket?> GetByIdWithCommentsAsync(int id);

    Task AddTicketAsync(Ticket ticket);

    Task AddCommentAsync(TicketComment comment);

    Task SaveChangesAsync();

    Task CloseTicketAsync(int ticketId);
}