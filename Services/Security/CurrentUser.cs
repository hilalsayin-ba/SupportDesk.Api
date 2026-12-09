namespace SupportDesk.Api.Services.Security;

public record CurrentUser(
    int Id,
    int CompanyId,
    string Role);