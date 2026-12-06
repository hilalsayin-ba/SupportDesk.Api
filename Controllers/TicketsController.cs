using Microsoft.AspNetCore.Mvc;
using SupportDesk.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using SupportDesk.Api.Services.Interfaces;
using SupportDesk.Api.Services.Results;

namespace SupportDesk.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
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
        var result = await _ticketService.CreateTicketAsync(dto);

        if (result.Status == TicketOperationStatus.InvalidCategory)
        {
            return BadRequest(new
            {
                message = "Geçerli bir kategori seçilmelidir."
            });
        }

        if (result.Status == TicketOperationStatus.InvalidPriority)
        {
            return BadRequest(new
            {
                message = "Geçerli bir öncelik seçilmelidir."
            });
        }

        if (result.Status == TicketOperationStatus.Success)
        {
            return Ok(result.Ticket);
        }

        return StatusCode(500);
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

        if (result.Status == TicketOperationStatus.InvalidStaff)
        {
            return BadRequest(new
            {
                message = "Geçerli bir destek personeli seçilmelidir."
            });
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
    public async Task<IActionResult> UpdateStatus(
        int id, [FromBody] UpdateTicketStatusDto dto)
    {
        var result = await _ticketService.UpdateStatusAsync(id, dto);

        if (result.Status == TicketOperationStatus.NotFound)
        {
            return NotFound();
        }

        if (result.Status == TicketOperationStatus.InvalidStatus)
        {
            return BadRequest(new
            {
                message = "Geçerli bir durum seçilmelidir."
            });
        }

        if (result.Status == TicketOperationStatus.Conflict)
        {
            return Conflict(new
            {
                message = "Concurrency conflict detected."
            });
        }

        if (result.Status == TicketOperationStatus.Success)
        {
            return Ok(result.Ticket);
        }

        return StatusCode(500);
    }
}