using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MiniHelpdesk.Interfaces;
using MiniHelpdesk.Models;
using MiniHelpdesk.Models.Enums;
using MiniHelpdesk.ViewModels.Ticket;
using System.Security.Claims;

namespace MiniHelpdesk.Controllers;

[Authorize]
public class TicketController : Controller
{
    private readonly ITicketService _ticketService;
    private readonly ICommentService _commentService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<TicketController> _logger;

    public TicketController(
        ITicketService ticketService,
        ICommentService commentService,
        UserManager<ApplicationUser> userManager,
        ILogger<TicketController> logger)
    {
        _ticketService = ticketService;
        _commentService = commentService;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<IActionResult> Index(TicketFilterViewModel filter)
    {
        var model = await _ticketService.GetTicketsAsync(filter);
        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var model = await _ticketService.GetTicketDetailAsync(id);
        if (model == null)
        {
            return NotFound();
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int ticketId, string newComment)
    {
        if (string.IsNullOrWhiteSpace(newComment))
        {
            TempData["Error"] = "Comment cannot be empty";
            return RedirectToAction(nameof(Details), new { id = ticketId });
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        await _commentService.AddCommentAsync(ticketId, newComment, userId!);

        TempData["Success"] = "Comment added successfully";
        return RedirectToAction(nameof(Details), new { id = ticketId });
    }

    public async Task<IActionResult> Create()
    {
        var model = await _ticketService.GetCreateViewModelAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TicketCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = (await _ticketService.GetCreateViewModelAsync()).Categories;
            return View(model);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var ticketNo = await _ticketService.CreateTicketAsync(model, userId!);

        TempData["Success"] = $"Ticket {ticketNo} created successfully";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _ticketService.GetEditViewModelAsync(id);
        if (model == null)
        {
            return NotFound();
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TicketEditViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            var viewModel = await _ticketService.GetEditViewModelAsync(id);
            if (viewModel != null)
            {
                model.Categories = viewModel.Categories;
                model.StaffMembers = viewModel.StaffMembers;
            }
            return View(model);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        await _ticketService.UpdateTicketAsync(model, userId!);

        TempData["Success"] = "Ticket updated successfully";
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var model = await _ticketService.GetTicketDetailAsync(id);
        if (model == null)
        {
            return NotFound();
        }
        return View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _ticketService.DeleteTicketAsync(id);
        TempData["Success"] = "Ticket deleted successfully";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, string status)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        await _ticketService.ChangeStatusAsync(id, status, userId!);

        TempData["Success"] = $"Ticket status changed to {status}";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(int id, string? assignedToUserId)
    {
        await _ticketService.AssignTicketAsync(id, assignedToUserId);

        TempData["Success"] = "Ticket assigned successfully";
        return RedirectToAction(nameof(Details), new { id });
    }
}
