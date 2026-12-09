namespace SupportDesk.Api.DTOs;

public record CustomerTicketResponseDto(
    int Id,
    string TicketCode,
    string Title,
    string Description,
    string Status,
    DateTime CreatedAt);