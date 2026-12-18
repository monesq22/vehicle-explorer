using VehicleExplorer.Domain;
using VehicleExplorer.Domain.Aggregates.VehicleModels.ValueObjects;
using VehicleExplorer.Domain.SeedWork;
using VehicleExplorer.Tests.Fakes;

namespace VehicleExplorer.Tests.Domain
{
    public class ModelYearTests
    {
        private readonly FakeAppClock _clock = new(2026);

        [Theory]
        [InlineData(1981)]
        [InlineData(2015)]
        [InlineData(2027)] // next year is allowed
        public void Create_accepts_years_in_range(int year)
        {
            var modelYear = ModelYear.Create(year, _clock);

            Assert.Equal(year, modelYear.Value);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1980)]
        [InlineData(2028)]
        public void Create_rejects_years_out_of_range(int year)
        {
            var exception = Assert.Throws<BusinessException>(() => ModelYear.Create(year, _clock));

            Assert.Equal(VehicleExplorerExceptionsCodes.InvalidModelYear, exception.Code);
        }

        [Fact]
        public void Two_model_years_with_the_same_value_are_equal()
        {
            Assert.Equal(ModelYear.Create(2015, _clock), ModelYear.Create(2015, _clock));
        }
    }
}
