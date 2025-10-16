using Microsoft.EntityFrameworkCore;
using ps.data.IRepository;
using ps.data.Models;

namespace ps.data.Repository
{
    public class ResultRepository : BaseRepository<Result>, IResultRepository
    {
        public ResultRepository(PowerStarContext context) : base(context) { }

        /// <summary>
        /// Retrieves top results.
        /// </summary>
        /// <param name="numberOfPlayers">Number of top results.</param>
        /// <returns>
        /// A list of results.
        /// </returns>     
        public async Task<List<Result>> GetTopPlayers(int numberOfPlayers = 10)
        {
            List<Result> resultsFromDb = await _context.Results
                .Where(r => r.IsActive)
                .ToListAsync();

            List<Result> results = resultsFromDb
                .GroupBy(r => r.Name)
                .Select(g => g.OrderByDescending(r => Convert.ToInt32(r.Score)).First())
                .OrderByDescending(r => Convert.ToInt32(r.Score))
                .Take(numberOfPlayers)
                .ToList();

            return results;
        }
    }
}
