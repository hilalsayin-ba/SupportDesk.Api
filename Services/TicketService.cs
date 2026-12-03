using Microsoft.EntityFrameworkCore;
using SupportDesk.Api.Data;
using SupportDesk.Api.Models;
using SupportDesk.Api.Services.Interfaces;
using SupportDesk.Api.DTOs;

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

    public async Task<Ticket> CreateTicketAsync(CreateTicketDto dto)
    {
        var category = await _context.Categories
            .FindAsync(dto.CategoryId);

        int slaHours = category?.SlaHours ?? 24;

        var ticket = new Ticket
        {
            TicketCode = $"TCK-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(1000, 9999)}",
            Title = dto.Title,
            Description = dto.Description,
            CustomerId = dto.CustomerId,
            CompanyId = dto.CompanyId,
            CategoryId = dto.CategoryId,
            Priority = dto.Priority,
            Status = "Yeni",
            SlaDeadline = DateTime.UtcNow.AddHours(slaHours),
            CreatedAt = DateTime.UtcNow,
            RowVersion = DateTime.UtcNow
        };

        _context.Tickets.Add(ticket);

        await _context.SaveChangesAsync();

        return ticket;
    }
}