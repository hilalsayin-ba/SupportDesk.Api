using SupportDesk.Api.Models;
using SupportDesk.Api.DTOs;
using SupportDesk.Api.Services.Results;
using SupportDesk.Api.Services.Security;

namespace SupportDesk.Api.Services.Interfaces;

public interface ITicketService
{
    Task<List<TicketListResponseDto>> GetTicketsAsync(
    CurrentUser currentUser);

    Task<TicketOperationResult> CreateTicketAsync(CreateTicketDto dto);

    Task<TicketOperationResult> AssignTicketAsync(int id, int staffId);

    Task<TicketOperationResult> UpdateStatusAsync(
    int id, UpdateTicketStatusDto dto);
}