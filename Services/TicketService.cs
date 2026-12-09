using Microsoft.EntityFrameworkCore;
using SupportDesk.Api.Data;
using SupportDesk.Api.Models;
using SupportDesk.Api.Services.Interfaces;
using SupportDesk.Api.DTOs;
using SupportDesk.Api.Services.Results;
using SupportDesk.Api.Services.Security;

namespace SupportDesk.Api.Services;

public class TicketService : ITicketService
{
    private readonly SupportDeskDbContext _context;

    public TicketService(SupportDeskDbContext context)
    {
        _context = context;
    }

    public async Task<List<TicketListResponseDto>> GetTicketsAsync(
    CurrentUser currentUser)
    {
        var query = _context.Tickets
            .AsNoTracking()
            .Where(t => t.CompanyId == currentUser.CompanyId);

        query = currentUser.Role switch
        {
            UserRoles.Customer =>
                query.Where(t => t.CustomerId == currentUser.Id),

            UserRoles.SupportStaff =>
                query.Where(t => t.AssignedStaffId == currentUser.Id),

            UserRoles.Admin => query,

            _ => query.Where(t => false)
        };

        return await query
            .Select(t => new TicketListResponseDto
            {
                Id = t.Id,
                TicketCode = t.TicketCode,
                Title = t.Title,
                Description = t.Description,

                CustomerId = t.CustomerId,
                CustomerName = t.Customer.FullName,

                CompanyId = t.CompanyId,
                CompanyName = t.Company.Name,

                CategoryId = t.CategoryId,
                CategoryName = t.Category.Name,

                AssignedStaffId = t.AssignedStaffId,
                AssignedStaffName = t.AssignedStaff != null
                        ? t.AssignedStaff.FullName
                        : null,

                Status = t.Status,
                Priority = t.Priority,
                SlaDeadline = t.SlaDeadline,
                CreatedAt = t.CreatedAt,
                RowVersion = t.RowVersion
            })
                .ToListAsync();
    }

    public async Task<TicketOperationResult> CreateTicketAsync(
    CreateTicketDto dto)
    {
        var category = await _context.Categories
    .FindAsync(dto.CategoryId);

        if (category == null)
        {
            return new TicketOperationResult
            {
                Status = TicketOperationStatus.InvalidCategory
            };
        }

        if (!TicketPriorities.IsValid(dto.Priority))
        {
            return new TicketOperationResult
            {
                Status = TicketOperationStatus.InvalidPriority
            };
        }

        int slaHours = category.SlaHours;

        var ticket = new Ticket
        {
            TicketCode = $"TCK-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(1000, 9999)}",
            Title = dto.Title,
            Description = dto.Description,
            CustomerId = dto.CustomerId,
            CompanyId = dto.CompanyId,
            CategoryId = dto.CategoryId,
            Priority = dto.Priority,
            Status = TicketStatuses.New,
            SlaDeadline = DateTime.UtcNow.AddHours(slaHours),
            CreatedAt = DateTime.UtcNow,
            RowVersion = DateTime.UtcNow
        };

        _context.Tickets.Add(ticket);

        await _context.SaveChangesAsync();

        return new TicketOperationResult
        {
            Status = TicketOperationStatus.Success,
            Ticket = ticket
        };
    }

    public async Task<TicketOperationResult> AssignTicketAsync(
    int id, int staffId)
    {
        var ticket = await _context.Tickets.FindAsync(id);

        if (ticket == null)
        {
            return new TicketOperationResult
            {
                Status = TicketOperationStatus.NotFound
            };
        }

        var isValidStaff = await _context.Users
    .AnyAsync(u => u.Id == staffId
        && u.Role == UserRoles.SupportStaff);

        if (!isValidStaff)
        {
            return new TicketOperationResult
            {
                Status = TicketOperationStatus.InvalidStaff
            };
        }

        ticket.AssignedStaffId = staffId;

        if (ticket.Status == TicketStatuses.New)
        {
            ticket.Status = TicketStatuses.InProgress;
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return new TicketOperationResult
            {
                Status = TicketOperationStatus.Conflict
            };
        }

        return new TicketOperationResult
        {
            Status = TicketOperationStatus.Success,
            Ticket = ticket
        };
    }

    public async Task<TicketOperationResult> UpdateStatusAsync(
    int id, UpdateTicketStatusDto dto)
    {
        var ticket = await _context.Tickets.FindAsync(id);

        if (ticket == null)
        {
            return new TicketOperationResult
            {
                Status = TicketOperationStatus.NotFound
            };
        }

        if (!TicketStatuses.IsValid(dto.Status))
        {
            return new TicketOperationResult
            {
                Status = TicketOperationStatus.InvalidStatus
            };
        }

        _context.Entry(ticket)
            .Property(t => t.RowVersion)
            .OriginalValue = dto.RowVersion;

        ticket.Status = dto.Status;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return new TicketOperationResult
            {
                Status = TicketOperationStatus.Conflict
            };
        }

        return new TicketOperationResult
        {
            Status = TicketOperationStatus.Success,
            Ticket = ticket
        };
    }
}