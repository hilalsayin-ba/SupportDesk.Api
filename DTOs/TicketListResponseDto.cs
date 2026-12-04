namespace SupportDesk.Api.DTOs;

public class TicketListResponseDto
{
    public int Id { get; set; }

    public string TicketCode { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public int CompanyId { get; set; }

    public string? CompanyName { get; set; }

    public int CategoryId { get; set; }

    public string? CategoryName { get; set; }

    public int? AssignedStaffId { get; set; }

    public string? AssignedStaffName { get; set; }

    public string Status { get; set; } = string.Empty;

    public string Priority { get; set; } = string.Empty;

    public DateTime SlaDeadline { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime RowVersion { get; set; }
}