using SupportDesk.Api.Models;
using SupportDesk.Api.DTOs;

namespace SupportDesk.Api.Services.Interfaces;

public interface ITicketService
{
    Task<List<Ticket>> GetTicketsAsync();

    Task<Ticket> CreateTicketAsync(CreateTicketDto dto);
}