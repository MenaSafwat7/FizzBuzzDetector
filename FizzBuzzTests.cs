using Xunit;

namespace FizzBuzzDetector.Tests
{
    public class FizzBuzzDetectorTests
    {
        [Fact]
        public void WordAtPosition3ShouldBeFizz()
        {
            var detector = new FizzBuzzDetector();
            var result = detector.getOverlappings("Coding is awesome");

            Assert.Contains("Fizz", result.output);
        }

        [Fact]
        public void WordAtPosition5ShouldBeBuzz()
        {
            var detector = new FizzBuzzDetector();
            var result = detector.getOverlappings("We love writing clean code");

            Assert.Contains("Buzz", result.output);
        }

        [Fact]
        public void WordAtPosition15ShouldBeFizzBuzz()
        {
            var detector = new FizzBuzzDetector();
            string input = "Mary had a little lamb\nLittle lamb, little lamb\nMary had a little lamb\nIt's fleece was white as snow";

            var result = detector.getOverlappings(input);

            Assert.Contains("FizzBuzz", result.output);
        }

        [Fact]
        public void PunctuationAndNewLinesShouldBeSkipped()
        {
            var detector = new FizzBuzzDetector();
            var result = detector.getOverlappings("Hello,\nworld");

            Assert.Equal(0, result.count);
        }

        [Fact]
        public void TotalCountShouldBeCorrectForStandardInput()
        {
            var detector = new FizzBuzzDetector();
            string input = "Mary had a little lamb\nLittle lamb, little lamb\nMary had a little lamb\nIt's fleece was white as snow";

            var result = detector.getOverlappings(input);

            Assert.Equal(9, result.count);
        }
    }
}