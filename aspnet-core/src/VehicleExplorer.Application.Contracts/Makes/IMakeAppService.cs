using VehicleExplorer.Application.Contracts.Makes.Dto;
using VehicleExplorer.Application.Contracts.Shared.Dto;

namespace VehicleExplorer.Application.Contracts.Makes
{
    public interface IMakeAppService
    {
        /// <summary>
        /// Get makes whose name contains the search term, best matches first
        /// </summary>
        /// <param name="input"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<ListResultDto<MakeDto>> GetMakesAutoCompleteAsync(GetMakesInput input, CancellationToken cancellationToken = default);
    }
}
