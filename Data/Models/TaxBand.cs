using System.ComponentModel.DataAnnotations;

namespace Data
{
    public class TaxBand : EntityBase
    {
        public int BandStart { get; set; }

        public int? BandEnd { get; set; }

        public decimal TaxRate { get; set; }
    }
}
