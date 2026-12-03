using Microsoft.EntityFrameworkCore;
using SupportDesk.Api.Data;
using SupportDesk.Api.Models;
using SupportDesk.Api.Services.Interfaces;

namespace SupportDesk.Api.Services;

public class TicketService : ITicketService
{
    private readonly SupportDeskDbContext _context;

    public TicketService(SupportDeskDbContext context)
    {
        _context = context;
    }

    public async Task<List<Ticket>> GetTicketsAsync()
    {
        return await _context.Tickets
            .Include(t => t.Company)
            .Include(t => t.Customer)
            .Include(t => t.Category)
            .Include(t => t.AssignedStaff)
            .ToListAsync();
    }
}