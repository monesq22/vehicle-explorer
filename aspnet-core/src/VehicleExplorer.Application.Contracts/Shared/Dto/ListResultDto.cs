namespace VehicleExplorer.Application.Contracts.Shared.Dto
{
    /// <summary>
    /// Wraps a list so the response shape can grow later (paging, totals) without breaking clients.
    /// </summary>
    public class ListResultDto<T>
    {
        public IReadOnlyList<T> Items { get; set; }

        public ListResultDto()
        {
            Items = Array.Empty<T>();
        }

        public ListResultDto(IReadOnlyList<T> items)
        {
            Items = items;
        }
    }
}
