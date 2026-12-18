namespace VehicleExplorer.Application.Contracts.Shared.Dto
{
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
