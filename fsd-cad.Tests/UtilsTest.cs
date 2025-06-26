using Microsoft.VisualStudio.TestTools.UnitTesting;
using dataflow_cs.Utils.CADUtils;

namespace fsd_cad.Tests
{
    [TestClass]
    public class UtilsCommonTests
    {
        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsIsTwoNumEqual_NumbersWithinTolerance_ReturnsTrue()
        {
            // Arrange
            double num1 = 1.0001;
            double num2 = 1.0002;
            double tolerance = 0.001;

            // Act
            bool result = UtilsCommon.UtilsIsTwoNumEqual(num1, num2, tolerance);

            // Assert
            Assert.IsTrue(result, "The numbers should be considered equal within the specified tolerance.");
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsIsTwoNumEqual_NumbersOutsideTolerance_ReturnsFalse()
        {
            // Arrange
            double num1 = 1.001;
            double num2 = 1.002;
            double tolerance = 0.0005;

            // Act
            bool result = UtilsCommon.UtilsIsTwoNumEqual(num1, num2, tolerance);

            // Assert
            Assert.IsFalse(result, "The numbers should not be considered equal as their difference is greater than the tolerance.");
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsIsTwoNumEqual_NumbersDifferenceEqualsTolerance_ReturnsFalse()
        {
            // Arrange
            double num1 = 1.0;
            double num2 = 1.001;
            double tolerance = 0.001;

            // Act
            bool result = UtilsCommon.UtilsIsTwoNumEqual(num1, num2, tolerance);

            // Assert
            Assert.IsFalse(result, "The numbers should not be considered equal when their difference is exactly the tolerance.");
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsIsTwoNumEqual_WithNegativeNumbers_ReturnsTrue()
        {
            // Arrange
            double num1 = -1.0001;
            double num2 = -1.0002;
            double tolerance = 0.001;

            // Act
            bool result = UtilsCommon.UtilsIsTwoNumEqual(num1, num2, tolerance);

            // Assert
            Assert.IsTrue(result, "The function should correctly handle negative numbers within tolerance.");
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsIsTwoNumEqual_WithZeroToleranceAndEqualNumbers_ReturnsTrue()
        {
            // Arrange
            double num1 = 5.0;
            double num2 = 5.0;
            double tolerance = 0.0;

            // Act
            bool result = UtilsCommon.UtilsIsTwoNumEqual(num1, num2, tolerance);

            // Assert
            Assert.IsTrue(result, "The function should return true for identical numbers with zero tolerance.");
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsIsTwoNumEqual_WithZeroToleranceAndUnequalNumbers_ReturnsFalse()
        {
            // Arrange
            double num1 = 5.0000001;
            double num2 = 5.0;
            double tolerance = 0.0;

            // Act
            bool result = UtilsCommon.UtilsIsTwoNumEqual(num1, num2, tolerance);

            // Assert
            Assert.IsFalse(result, "The function should return false for different numbers with zero tolerance.");
        }
    }
}