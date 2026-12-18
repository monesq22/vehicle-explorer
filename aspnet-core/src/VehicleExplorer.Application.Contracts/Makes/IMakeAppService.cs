using VehicleExplorer.Application.Contracts.Makes.Dto;
using VehicleExplorer.Application.Contracts.Shared.Dto;

namespace VehicleExplorer.Application.Contracts.Makes
{
    public interface IMakeAppService
    {
        Task<ListResultDto<MakeDto>> GetMakesAutoCompleteAsync(GetMakesInput input, CancellationToken cancellationToken = default);
    }
}
