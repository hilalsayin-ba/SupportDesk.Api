namespace SupportDesk.Api.Services.Results;

public enum TicketOperationStatus
{
    Success = 1,
    NotFound = 2,
    Conflict = 3,
    InvalidStaff = 4,
    InvalidCategory = 5,
    InvalidPriority = 6,
    InvalidStatus = 7
}