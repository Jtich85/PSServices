using ps.data.Models;

namespace ps.data.IRepository
{
    public interface IResultRepository : IBaseRepository<Result>
    {
        /// <summary>
        /// Retrieves top results.
        /// </summary>
        /// <param name="numberOfPlayers">Number of top results.</param>
        /// <returns>
        /// A list of results.
        /// </returns>
        Task<List<Result>> GetTopPlayers(int numberOfPlayers = 10);
    }
}
