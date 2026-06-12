using MiniHelpdesk.Models;

namespace MiniHelpdesk.ViewModels;

public class TicketDetailsViewModel
{
    public Ticket Ticket { get; set; } = null!;

    public List<TicketComment> Comments { get; set; } = new();
}