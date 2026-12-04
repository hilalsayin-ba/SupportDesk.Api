using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Api.Data;
using SupportDesk.Api.DTOs;
using SupportDesk.Api.Models;
using Microsoft.AspNetCore.Authorization;
using SupportDesk.Api.Services.Interfaces;
using SupportDesk.Api.Services.Results;

namespace SupportDesk.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly SupportDeskDbContext _context;
    private readonly ITicketService _ticketService;

    public TicketsController(
        SupportDeskDbContext context,
        ITicketService ticketService)
    {
        _context = context;
        _ticketService = ticketService;
    }

    // GET: api/tickets
    [HttpGet]
    public async Task<IActionResult> GetTickets()
    {
        var tickets = await _ticketService.GetTicketsAsync();

        return Ok(tickets);
    }
    // POST: api/tickets (SLA Hesaplamalı Talep Oluşturma)
    [HttpPost]
    public async Task<IActionResult> CreateTicket(
        [FromBody] CreateTicketDto dto)
    {
        var ticket = await _ticketService.CreateTicketAsync(dto);

        return Ok(ticket);
    }

    // PUT: api/tickets/{id}/assign (Personele Atama)
    [HttpPut("{id}/assign")]
    public async Task<IActionResult> AssignTicket(
        int id, [FromBody] int staffId)
    {
        var result = await _ticketService.AssignTicketAsync(id, staffId);

        if (result.Status == TicketOperationStatus.NotFound)
        {
            return NotFound(new { message = "Talep bulunamadı." });
        }

        if (result.Status == TicketOperationStatus.Conflict)
        {
            return Conflict("Bu talep başka bir kullanıcı tarafından güncellendi. Lütfen sayfayı yenileyip tekrar deneyin.");
        }

        if (result.Status == TicketOperationStatus.Success)
        {
            return Ok(result.Ticket);
        }

        return StatusCode(500);
    }

    // PUT: api/tickets/{id}/status (Durum Güncelleme)
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTicketStatusDto dto)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) return NotFound();

        // EF Core'a orijinal rowVersion değerini bildiriyoruz
        _context.Entry(ticket).Property(t => t.RowVersion).OriginalValue = dto.RowVersion;

        ticket.Status = dto.Status;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { message = "Concurrency conflict detected." });
        }

        return Ok(ticket);
    }
}