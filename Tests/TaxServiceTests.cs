using Infrastructure;
using Moq;
using Moq.EntityFrameworkCore;
using TaxEngine;

namespace Tests
{
    public class TaxServiceTests
    {
        private readonly Mock<TaxService> _taxServiceMock;
        private readonly Mock<TaxContext> _taxContextMock;

        public TaxServiceTests()
        {
            _taxContextMock = new Mock<TaxContext>();
            _taxServiceMock = new Mock<TaxService>(_taxContextMock.Object);

            _taxContextMock.Setup(x => x.TaxBands).ReturnsDbSet(Common.GetTaxBands());
        }

        [Fact]
        public void TestAnnualTaxToPay()
        {
            // Arrange
            var salary = 60000;
            var expectedTax = 12530;

            // Act
            var taxToPay = _taxServiceMock.Object.CalculateTaxForAnnualSalary(salary);

            // Assert
            Assert.Equal(expectedTax, taxToPay);
        }

        [Theory]
        [InlineData(14000, 1610)]
        [InlineData(48000, 8750)]
        [InlineData(70000, 15680)]
        [InlineData(80000, 19230)]
        public void TestMaxTaxPerBand(decimal salary, decimal expectedTax)
        {
            // Act
            var taxToPay = _taxServiceMock.Object.CalculateTaxForAnnualSalary(salary);

            // Assert
            Assert.Equal(expectedTax, taxToPay);
        }

        [Theory]
        [InlineData(7000, 805)]
        [InlineData(31000, 5180)]
        [InlineData(59000, 12215)]
        public void TestTaxBetweenBands(decimal salary, decimal expectedTax)
        {
            // Act
            var taxToPay = _taxServiceMock.Object.CalculateTaxForAnnualSalary(salary);

            // Assert
            Assert.Equal(expectedTax, taxToPay);
        }

        [Fact]
        public void TestNegativeSalary()
        {
            // Arrange
            var salary = -500;
            var expectedTax = 0;

            // Act
            var taxToPay = _taxServiceMock.Object.CalculateTaxForAnnualSalary(salary);

            // Assert
            Assert.Equal(expectedTax, taxToPay);
        }
    }
}
