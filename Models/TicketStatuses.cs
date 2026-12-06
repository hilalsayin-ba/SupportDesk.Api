namespace SupportDesk.Api.Models;

public static class TicketStatuses
{
    public const string New = "Yeni";
    public const string InProgress = "İşlemde";
    public const string Resolved = "Çözüldü";

    public static bool IsValid(string? status)
    {
        return status == New ||
               status == InProgress ||
               status == Resolved;
    }
}