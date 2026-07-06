using Data;

namespace Tests
{
    internal class Common
    {
        internal static List<TaxBand> GetTaxBands()
        {
            var taxBands = new List<TaxBand>
            {
                new() { Id = 0, BandStart = 0, BandEnd = 14000, TaxRate = 11.50m },
                new() { Id = 1, BandStart = 14000, BandEnd = 48000, TaxRate = 21.00m },
                new() { Id = 2, BandStart = 48000, BandEnd = 70000, TaxRate = 31.50m },
                new() { Id = 3, BandStart = 70000, TaxRate = 35.50m }
            };

            return taxBands;
        }
    }
}
