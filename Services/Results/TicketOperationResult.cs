using SupportDesk.Api.Models;

namespace SupportDesk.Api.Services.Results;

public class TicketOperationResult
{
    public TicketOperationStatus Status { get; set; }

    public Ticket? Ticket { get; set; }
}