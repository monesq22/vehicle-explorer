using VehicleExplorer.Application.Contracts.Makes;
using VehicleExplorer.Application.Contracts.Makes.Dto;
using VehicleExplorer.Application.Contracts.Shared.Dto;
using VehicleExplorer.Domain.Aggregates.Makes.ValueObjects;

namespace VehicleExplorer.Application.Makes
{
    public class MakeAppService : IMakeAppService
    {
        private readonly IMakeQueries _makeQueries;

        public MakeAppService(IMakeQueries makeQueries)
        {
            _makeQueries = makeQueries;
        }

        public async Task<ListResultDto<MakeDto>> GetMakesAutoCompleteAsync(GetMakesInput input, CancellationToken cancellationToken = default)
        {
            var term = MakeSearchTerm.Create(input.Search);

            // vPIC has no search endpoint, so we filter the (cached) full list in memory.
            var makes = await _makeQueries.GetAllMakesAsync(cancellationToken);

            var result = makes
                .Where(make => make.Matches(term))
                .OrderBy(make => make.GetSearchRank(term))
                .ThenBy(make => make.Name, StringComparer.OrdinalIgnoreCase)
                .Take(input.MaxResultCount)
                .Select(make => make.ToDto())
                .ToList();

            return new ListResultDto<MakeDto>(result);
        }
    }
}
