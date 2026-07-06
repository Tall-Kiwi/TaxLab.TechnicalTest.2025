using Infrastructure;
using Moq;
using Moq.EntityFrameworkCore;
using TaxEngine;
using TaxLab.TechnicalTest.Server.Controllers;

namespace Tests
{
    public class TaxControllerTests
    {
        private readonly Mock<TaxController> _taxControllerMock;
        private readonly Mock<TaxService> _taxServiceMock;
        private readonly Mock<TaxContext> _taxContextMock;

        public TaxControllerTests()
        {
            _taxContextMock = new Mock<TaxContext>();
            _taxServiceMock = new Mock<TaxService>(_taxContextMock.Object);
            _taxControllerMock = new Mock<TaxController>(_taxServiceMock.Object);

            _taxContextMock.Setup(x => x.TaxBands).ReturnsDbSet(Common.GetTaxBands());
        }

        [Fact]
        public void TestAnnualTaxToPay()
        {
            // Arrange
            var salary = 60000;
            var taxRequest = new TaxController.TaxRequest { AnnualSalary = salary };
            var expectedTax = 12530;

            // Act
            var taxToPay = _taxControllerMock.Object.Post(taxRequest);

            // Assert
            Assert.Equal(expectedTax, taxToPay);
        }

        [Fact]
        public void TestNegativeSalary()
        {
            // Arrange
            var salary = -500;
            var taxRequest = new TaxController.TaxRequest { AnnualSalary = salary };
            var expectedTax = 0;

            // Act
            var taxToPay = _taxControllerMock.Object.Post(taxRequest);

            // Assert
            Assert.Equal(expectedTax, taxToPay);
        }
    }
}
