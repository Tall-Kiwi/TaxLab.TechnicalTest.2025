using Microsoft.AspNetCore.Mvc;
using TaxEngine;

namespace TaxLab.TechnicalTest.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TaxController(ITaxService taxService) : ControllerBase
    {
        [HttpPost(Name = "GetTaxToPay")]
        public decimal Post([FromBody] TaxRequest taxRequest)
        {
            try
            {
                return Math.Round(taxService.CalculateTaxForAnnualSalary(taxRequest.AnnualSalary), 2);
            }
            catch (Exception ex)
            {
                // Log exception
                // TODO: Add Logger

                // In the case of an exception return 0.
                // (Depending on the desired user experience a message could also be returned to inform the user that something went wrong)
                return 0m;
            }
        }

        public class TaxRequest
        {
            public required decimal AnnualSalary { get; set; }
        }
    }
}
