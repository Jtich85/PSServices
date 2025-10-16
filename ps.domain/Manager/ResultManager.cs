using ps.data.IRepository;
using ps.data.Models;
using ps.data.Repository;
using ps.data.ViewModels;
using ps.domain.IManager;

namespace ps.domain.Manager
{
    /// <summary>
    //  Manager to acces Result entity
    //  </summary>
    public class ResultManager : BaseManager<ResultViewModel, Result>, IResultManager
    {
        private readonly IResultRepository _resultRepository;

        public ResultManager(IResultRepository repository) : base(repository)
        {
            _resultRepository = repository;
        }

        /// <summary>
        // Converts view model on entity       
        // <param name="viewModel"></param>
        // <returns>
        // Result
        // </returns>
        /// </summary>
        public override Result AddConverter(ResultViewModel viewModel)
        {
            return new Result()
            {              
                Score = viewModel.Score,
                Name = viewModel.Name,              
                CreatedAt = viewModel.CreatedAt,
                UpdatedAt = viewModel.UpdatedAt,
                IsActive = true
            };
        }

        /// <summary>
        // Convert a collection of entity on view models collection      
        // <param name="entities"></param>
        // <returns>
        // List<Result>
        // </returns>
        /// </summary>
        public override List<ResultViewModel> CollectionConverter(List<Result> entities)
        {
            return entities.Select(e => new ResultViewModel
            {
                ResultId = e.ResultId,              
                Score = e.Score,
                Name = e.Name,              
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt,
                IsActive = e.IsActive
            }).ToList();
        }

        /// <summary>
        // Convert entity on view model       
        // <param name="entity"></param>
        // <returns>
        // ResultDto
        // </returns>
        /// </summary>
        public override ResultViewModel SingleConverter(Result entity)
        {
            return new ResultViewModel()
            {
                ResultId = entity.ResultId,           
                Score = entity.Score,
                Name = entity.Name,             
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt,
                IsActive = entity.IsActive
            };
        }

        /// <summary>
        // Update properties values to entity
        // <param name="viewModel"></param>
        // <param name="entity"></param>
        // <returns>
        // Result
        // </returns>
        /// </summary>  
        public override Result UpdatedConverter(ResultViewModel viewModel, Result entity)
        {
            entity.ResultId = viewModel.ResultId;           
            entity.Score = viewModel.Score;
            entity.Name = viewModel.Name;          
            entity.CreatedAt = viewModel.CreatedAt;
            entity.UpdatedAt = viewModel.UpdatedAt;
            entity.IsActive = viewModel.IsActive;

            return entity;
        }

        /// <summary>
        /// Retrieves top results.
        /// </summary>
        /// <param name="numberOfPlayers">Number of top results.</param>
        /// <returns>
        /// A list of results.
        /// </returns>             
        public async Task<List<Result>> GetTopPlayers(int numberOfPlayers = 10)
        {
            List<Result> results = await _resultRepository.GetTopPlayers();           

            return results;
        }
    }
}

