namespace InterDataSoft.API.Controllers;

using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using InterDataSoft.Application.DTOs;
using InterDataSoft.Application.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tickets = await _ticketService.GetAllTicketsAsync();
        return Ok(tickets);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(id);
        if (ticket == null) return NotFound(new { message = "Ticket non trouvé." });
        return Ok(ticket);
    }

    [HttpGet("company/{companyId}")]
    public async Task<IActionResult> GetByCompany(int companyId)
    {
        var tickets = await _ticketService.GetTicketsByCompanyAsync(companyId);
        return Ok(tickets);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTicketDto dto)
    {
        var created = await _ticketService.CreateTicketAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.IdTicket }, created);
    }

    // UC-06 : Modifier les détails généraux d'un ticket
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTicketDto dto)
    {
        var success = await _ticketService.UpdateTicketAsync(id, dto);
        if (!success) return NotFound(new { message = "Ticket non trouvé." });
        return NoContent();
    }

    // UC-08 : Modifier le statut
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTicketStatusDto dto)
    {
        var success = await _ticketService.UpdateStatusAsync(id, dto);
        if (!success) return NotFound(new { message = "Ticket non trouvé." });
        return NoContent();
    }

    // UC-07 : Assigner le ticket à un agent
    [HttpPut("{id}/assign")]
    public async Task<IActionResult> Assign(int id, [FromBody] AssignTicketDto dto)
    {
        var success = await _ticketService.AssignTicketAsync(id, dto);
        if (!success) return NotFound(new { message = "Ticket non trouvé." });
        return NoContent();
    }

    // UC-11 : Ajouter un commentaire au ticket
    [HttpPost("{id}/comments")]
    public async Task<IActionResult> AddComment(int id, [FromBody] AddCommentDto dto)
    {
        var success = await _ticketService.AddCommentAsync(id, dto);
        if (!success) return NotFound(new { message = "Ticket non trouvé." });
        return NoContent();
    }
}