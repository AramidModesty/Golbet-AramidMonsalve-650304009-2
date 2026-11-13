using GolBet.Entities.Enums;
using GolBet.Services.DTOs;
using GolBet.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;   // SelectList
using Microsoft.AspNetCore.Authorization;
using GolBet.Repositories.Data;
using GolBet.Services.Implementations;
using System.Security.Principal;
namespace GolBet.Web.Controllers;


public class MatchesController(IMatchService matchService) : Controller
{
    private readonly IMatchService _matchService = matchService;

    // GET /Matches            -> all matches
    // GET /Matches?status=Scheduled -> filtered board
    public async Task<IActionResult> Index(MatchStatus? status, string? searchTeam)
    {
        ViewBag.CurrentStatus = status;
        ViewBag.SearchTeam = searchTeam;
        var board = await _matchService.GetBoardAsync(status, searchTeam);
        return View(board);
    }
    // GET /Matches/Detail/3
    public async Task<IActionResult> Detail(int id)
    {
        var match = await _matchService.GetDetailAsync(id);
        if (match is null) return NotFound();   // HTTP 404
 
        return View(match);
    }
    public async Task<IActionResult> IndexSpecific(MatchStatus? status, string? homeTeam,string? awayTeam)
    {
        ViewBag.CurrentStatus= status;
        ViewBag.homeTeam=homeTeam;
        ViewBag.awayTeam=awayTeam;
        var board = await _matchService.GetForSpecificAsync(status,homeTeam,awayTeam);
        return View(board);
    }
    // GET /Matches/Create
    
    private ITeamService? _teamService;
    /*[Authorize(Roles = DbSeeder.AdminRole)]
    public ITeamService TeamsController(ITeamService teamService)
        => _teamService = teamService;*/
    
    [Authorize(Roles = DbSeeder.AdminRole)]   // only Admins can create matches
    public async Task<IActionResult> Create()
    {
        // //There's an error here.
        // await LoadTeamsAsync();
        // return View(new MatchFormDto());
        return View();
    }
    
    [HttpPost, ValidateAntiForgeryToken,
    Authorize(Roles = DbSeeder.AdminRole)]   // only Admins can create matches
    public async Task<IActionResult> Create(MatchFormDto dto)
    {
        if (!ModelState.IsValid)
        {
            //await LoadTeamsAsync();
            return View(dto);
        }
    
        try
        {
            await _matchService.CreateAsync(dto);
            TempData["Success"] = "Partido creado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)      // business rule violated
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await LoadTeamsAsync();
            return View(dto);
        }
    }
    
    // GET /Matches/Edit/5  y  POST /Matches/Edit  siguen el mismo molde
    // (con GetForEditAsync y UpdateAsync);
    // POST /Matches/Deactivate/5 es idéntico al de Teams.

    private async Task LoadTeamsAsync()
    {
        var teams = await _teamService.GetAllAsync();
        ViewBag.Teams = new SelectList(teams, "Id", "Name");
    }
    // POST /Matches/Start/5
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = DbSeeder.AdminRole)]
    public async Task<IActionResult> Start(int id)
    {
        try
        {
            await _matchService.StartMatchAsync(id);
            TempData["Success"] = "¡Partido en juego! Las apuestas quedaron cerradas.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
    
        return RedirectToAction(nameof(Detail), new { id });
    }
 
    // GET /Matches/Close/5  -> the score form
    [Authorize(Roles = DbSeeder.AdminRole)]
    public async Task<IActionResult> Close(int id)
    {
        var match = await _matchService.GetDetailAsync(id);
        if (match is null) return NotFound();
    
        ViewBag.Match = match;   // header data for the view
        return View(new MatchResultFormDto { MatchId = id });
    }
 
    // POST /Matches/Close  -> close and resolve
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = DbSeeder.AdminRole)]
    public async Task<IActionResult> Close(MatchResultFormDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Match = await _matchService.GetDetailAsync(dto.MatchId);
            return View(dto);
        }
    
        try
        {
            var summary = await _matchService.CloseMatchAsync(dto);
            TempData["Success"] =
                $"Partido cerrado {dto.HomeGoals}-{dto.AwayGoals}. " +
                $"{summary.ResolvedBets} apuestas resueltas: {summary.WonBets} ganadas, " +
                $"{summary.TotalPaid:N0} FutCoins pagados.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
    
        return RedirectToAction(nameof(Detail), new { id = dto.MatchId });
    }
}
