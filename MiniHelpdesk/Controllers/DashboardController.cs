using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniHelpdesk.Interfaces;
using MiniHelpdesk.Models.Enums;
using MiniHelpdesk.ViewModels.Dashboard;

namespace MiniHelpdesk.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ITicketRepository _ticketRepository;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(ITicketRepository ticketRepository, ILogger<DashboardController> logger)
    {
        _ticketRepository = ticketRepository;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var viewModel = new DashboardViewModel
            {
                OpenTickets = await _ticketRepository.CountByStatusAsync(TicketStatus.Open),
                InProgressTickets = await _ticketRepository.CountByStatusAsync(TicketStatus.InProgress),
                ResolvedTickets = await _ticketRepository.CountByStatusAsync(TicketStatus.Resolved),
                ClosedTickets = await _ticketRepository.CountByStatusAsync(TicketStatus.Closed),
                LatestTickets = (await _ticketRepository.GetLatestTicketsAsync(5)).ToList()
            };

            viewModel.TotalTickets = viewModel.OpenTickets + viewModel.InProgressTickets + 
                                     viewModel.ResolvedTickets + viewModel.ClosedTickets;

            return View(viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading dashboard");
            TempData["ErrorMessage"] = "Failed to load dashboard data.";
            return View(new DashboardViewModel());
        }
    }
}
