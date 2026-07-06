using Data;

namespace Infrastructure
{
    public static class DbInitializer
    {
        public static void Initialize(TaxContext context)
        {
            // Look for any tax bands.
            if (context.TaxBands.Any())
            {
                return;   // DB has been seeded
            }

            // If the DB is still empty, populate tables with standard data.
            var taxBands = new TaxBand[]
            {
                new() { BandStart = 0, BandEnd = 14000, TaxRate = 11.50m },
                new() { BandStart = 14000, BandEnd = 48000, TaxRate = 21.00m },
                new() { BandStart = 48000, BandEnd = 70000, TaxRate = 31.50m },
                new() { BandStart = 70000, TaxRate = 35.50m }
            };

            context.TaxBands.AddRange(taxBands);
            context.SaveChanges();

        }
    }
}
