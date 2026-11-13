using GolBet.Entities.Enums;
using GolBet.Services.DTOs;
 
namespace GolBet.Services.Interfaces;

public interface IMatchService
{
    /// <summary>Match board: all active matches ordered by date.</summary>
    Task<IEnumerable<MatchDto>> GetBoardAsync(MatchStatus? status = null, string? team = null);
    /// <summary>Match detail page: all match data + total bets.</summary>
    Task<IEnumerable<MatchDto>> GetForSpecificAsync(MatchStatus? status = null,
        string? homeTeam = null, string? awayTeam=null);
    Task<MatchDetailDto?> GetDetailAsync(int id);
    Task<MatchFormDto?> GetForEditAsync(int id);
    Task<ResolutionSummaryDto> CloseMatchAsync(MatchResultFormDto dto);
    Task CreateAsync(MatchFormDto dto);
    Task UpdateAsync(MatchFormDto dto);
    Task StartMatchAsync(int id);
    Task DeactivateAsync(int id);

}

