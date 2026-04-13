using NUnit.Framework;
using RomanNumerals;

namespace RomanNumerals.Tests
{
    [TestFixture]
    public class RomanNumeralsTests
    {
        // --- Part 1 Tests ---

        [TestCase(1, "I")]
        [TestCase(7, "VII")]
        [TestCase(10, "X")]
        [TestCase(47, "XLVII")]
        [TestCase(684, "DCLXXXIV")]
        [TestCase(3000, "MMM")]
        public void ToRoman_ShouldConvertNumberToRomanString(int input, string expected)
        {
            // Act
            string actual = RomanNumerals.ToRoman(input);

            // Assert (Fixed: Changed Equals to AreEqual)
            Assert.That(actual, Is.EqualTo(expected));
        }

        // --- Part 2 Tests ---

        [TestCase("I", 1)]
        [TestCase("VII", 7)]
        [TestCase("X", 10)]
        [TestCase("XLVII", 47)]
        [TestCase("DCLXXXIV", 684)]
        [TestCase("MMM", 3000)]
        public void ToNumber_ShouldConvertRomanStringToNumber(string input, int expected)
        {
            // Act
            int actual = RomanNumerals.ToNumber(input);

            // Assert (Fixed: Changed Equals to AreEqual)
            Assert.That(actual, Is.EqualTo(expected));
        }
    }
}