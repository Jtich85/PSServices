using ps.data.Models;
using ps.data.ViewModels;

namespace ps.domain.IManager
{
    public interface IResultManager : IBaseManager<ResultViewModel, Result>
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

