namespace TaxEngine
{
    public interface ITaxService
    {
        decimal CalculateTaxForAnnualSalary(decimal annualSalary);
    }
}
