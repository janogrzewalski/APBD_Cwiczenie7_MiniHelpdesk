using MiniHelpdesk.Models;
using MiniHelpdesk.ViewModels;

namespace MiniHelpdesk.Services;

public interface ITicketService
{
    Task<List<Ticket>> GetTicketsAsync();

    Task<TicketDetailsViewModel?> GetDetailsAsync(int id);

    Task<int> CreateTicketWithFirstCommentAsync(CreateTicketViewModel model);

    Task CloseTicketAsync(int id);
}