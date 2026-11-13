// GolBet.Repositories/Interfaces/IMatchRepository.cs
using GolBet.Entities;
using GolBet.Entities.Enums;
 
namespace GolBet.Repositories.Interfaces;
 
public interface IMatchRepository : IGenericRepository<Match>
{
    Task<IEnumerable<Match>> GetAllWithTeamsAsync(MatchStatus? status = null, string? team=null);
    Task<IEnumerable<Match>> GetForSpecificAsync(MatchStatus? status = null, 
        string? homeTeam=null, string? awayTeam=null);
    Task<Match?> GetByIdWithDetailsAsync(int id);
}
