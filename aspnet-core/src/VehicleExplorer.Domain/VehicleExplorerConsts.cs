namespace VehicleExplorer.Domain
{
    public static class VehicleExplorerConsts
    {
        /// <summary>First model year of the standard 17-character VIN.</summary>
        public const int MinModelYear = 1981;

        /// <summary>Manufacturers publish next year's models early, so next year is allowed.</summary>
        public const int MaxModelYearsAhead = 1;

        public const int MakeSearchMinLength = 2;
        public const int MakeSearchMaxLength = 50;

        public const int MakeSearchDefaultResultCount = 20;
        public const int MakeSearchMaxResultCount = 100;

        public const int VehicleTypeNameMaxLength = 100;
    }
}
