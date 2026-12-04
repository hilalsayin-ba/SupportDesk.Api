namespace SupportDesk.Api.Models;

public static class TicketPriorities
{
    public const string Low = "Düşük";

    public const string Medium = "Orta";

    public const string High = "Yüksek";

    public static bool IsValid(string? priority)
    {
        return priority == Low
            || priority == Medium
            || priority == High;
    }
}