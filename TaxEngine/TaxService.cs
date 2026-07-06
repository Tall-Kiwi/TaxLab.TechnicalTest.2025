using Infrastructure;

namespace TaxEngine
{
    public class TaxService(TaxContext taxContext) : ITaxService, IDisposable
    {
        private bool _disposed;

        /// <summary>
        /// Calculates the tax to be paid for the given annual salary.
        /// </summary>
        /// <param name="annualSalary"></param>
        public decimal CalculateTaxForAnnualSalary(decimal annualSalary)
        {
            try
            {
                // If the annual salary is less than 0 then there is no tax to pay.
                if (annualSalary <= 0)
                    return 0m;

                // Retrieve tax bands from the database.
                var taxBands = taxContext.TaxBands;

                // Calculate tax
                var taxToPay = 0m;
                foreach (var taxBand in taxBands)
                {
                    var taxFromBand = 0m;

                    if (taxBand.BandEnd.HasValue && annualSalary >= taxBand.BandEnd)
                    {
                        taxFromBand = (taxBand.BandEnd.Value - taxBand.BandStart) * (taxBand.TaxRate / 100);
                    }
                    else if (annualSalary >= taxBand.BandStart)
                    {
                        taxFromBand = (annualSalary - taxBand.BandStart) * (taxBand.TaxRate / 100);
                    }

                    taxToPay += taxFromBand;
                }

                return taxToPay;
            }
            catch (Exception ex)
            {
                throw new Exception("Exception while calculating the tax for an annual salary.", ex);
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            Console.WriteLine("TaxService.Dispose");
            _disposed = true;

            GC.SuppressFinalize(this);
        }
    }
}
