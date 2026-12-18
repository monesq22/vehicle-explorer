using VehicleExplorer.Domain;
using VehicleExplorer.Domain.Aggregates.Makes;
using VehicleExplorer.Domain.Aggregates.Makes.ValueObjects;
using VehicleExplorer.Domain.SeedWork;

namespace VehicleExplorer.Tests.Domain
{
    public class MakeTests
    {
        [Fact]
        public void Create_trims_the_name()
        {
            var make = Make.Create(474, "  HONDA ");

            Assert.Equal("HONDA", make.Name);
        }

        [Fact]
        public void Create_rejects_invalid_id_or_blank_name()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Make.Create(0, "HONDA"));
            Assert.Throws<ArgumentException>(() => Make.Create(474, " "));
        }

        [Fact]
        public void Prefix_match_ranks_before_contains_match()
        {
            var term = MakeSearchTerm.Create("hon");

            Assert.True(Make.Create(474, "HONDA").GetSearchRank(term) < Make.Create(1, "SHONDA").GetSearchRank(term));
        }

        [Theory]
        [InlineData(null)]
        [InlineData(" a ")]
        public void Search_term_must_have_minimum_length(string? value)
        {
            var exception = Assert.Throws<BusinessException>(() => MakeSearchTerm.Create(value));

            Assert.Equal(VehicleExplorerExceptionsCodes.InvalidMakeSearchTerm, exception.Code);
        }
    }
}
