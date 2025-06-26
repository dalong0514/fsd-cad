using Microsoft.VisualStudio.TestTools.UnitTesting;
using dataflow_cs.Utils.CADUtils;

namespace fsd_cad.Tests.Utils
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
        public void UtilsIsTwoNumEqual_NumbersDifferenceEqualsTolerance_ReturnsTrue()
        {
            // Arrange
            double num1 = 1.0;
            double num2 = 1.001;
            double tolerance = 0.001;

            // Act
            bool result = UtilsCommon.UtilsIsTwoNumEqual(num1, num2, tolerance);

            // Assert
            Assert.IsTrue(result, "The numbers should be considered equal when their difference is exactly the tolerance.");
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

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsStringToDouble_ValidIntegerString_ReturnsDouble()
        {
            // Arrange
            string input = "123";
            double expected = 123.0;

            // Act
            double result = UtilsCommon.UtilsStringToDouble(input);

            // Assert
            Assert.AreEqual(expected, result, "The string '123' should be converted to the double 123.0.");
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsStringToDouble_ValidDoubleString_ReturnsDouble()
        {
            // Arrange
            string input = "123.456";
            double expected = 123.456;

            // Act
            double result = UtilsCommon.UtilsStringToDouble(input);

            // Assert
            Assert.AreEqual(expected, result, "The string '123.456' should be converted to the double 123.456.");
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsStringToDouble_InvalidString_ReturnsNaN()
        {
            // Arrange
            string input = "abc";

            // Act
            double result = UtilsCommon.UtilsStringToDouble(input);

            // Assert
            Assert.IsTrue(double.IsNaN(result), "An invalid string should result in NaN.");
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsStringToDouble_EmptyString_ReturnsNaN()
        {
            // Arrange
            string input = "";

            // Act
            double result = UtilsCommon.UtilsStringToDouble(input);

            // Assert
            Assert.IsTrue(double.IsNaN(result), "An empty string should result in NaN.");
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsStringToDouble_NaNString_ReturnsNaN()
        {
            // Arrange
            string input = "NaN";

            // Act
            double result = UtilsCommon.UtilsStringToDouble(input);

            // Assert
            Assert.IsTrue(double.IsNaN(result), "The string 'NaN' should result in NaN.");
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsStringToDouble_InfinityString_ReturnsInfinity()
        {
            // Arrange
            string input = "Infinity";

            // Act
            double result = UtilsCommon.UtilsStringToDouble(input);

            // Assert
            Assert.IsTrue(double.IsPositiveInfinity(result), "The string 'Infinity' should result in positive infinity.");
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsStringToDouble_NegativeInfinityString_ReturnsNegativeInfinity()
        {
            // Arrange
            string input = "-Infinity";

            // Act
            double result = UtilsCommon.UtilsStringToDouble(input);

            // Assert
            Assert.IsTrue(double.IsNegativeInfinity(result), "The string '-Infinity' should result in negative infinity.");
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsStringToDouble_StringWithSpaces_ReturnsDouble()
        {
            // Arrange
            string input = "  123.456  ";
            double expected = 123.456;

            // Act
            double result = UtilsCommon.UtilsStringToDouble(input);

            // Assert
            Assert.AreEqual(expected, result, "A string with leading/trailing spaces should be converted correctly.");
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsStringToDouble_ScientificNotationString_ReturnsDouble()
        {
            // Arrange
            string input = "1.23e-4";
            double expected = 0.000123;

            // Act
            double result = UtilsCommon.UtilsStringToDouble(input);

            // Assert
            Assert.AreEqual(expected, result, 1e-9, "A string in scientific notation should be converted correctly.");
        }

        [TestMethod]
        [TestCategory("CADUtils")]
        public void UtilsStringToDouble_NegativeNumberString_ReturnsNegativeDouble()
        {
            // Arrange
            string input = "-789.123";
            double expected = -789.123;

            // Act
            double result = UtilsCommon.UtilsStringToDouble(input);

            // Assert
            Assert.AreEqual(expected, result, "A string representing a negative number should be converted correctly.");
        }
    }
}