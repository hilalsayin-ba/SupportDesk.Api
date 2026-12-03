using SupportDesk.Api.Models;

namespace SupportDesk.Api.Services.Interfaces;

public interface ITicketService
{
    Task<List<Ticket>> GetTicketsAsync();
}