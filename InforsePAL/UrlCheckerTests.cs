using System;
using UrlShortener.Exceptions;
using UrlShortener.Helpers;
using Xunit;

namespace UrlShortener.Tests
{
    public class UrlCheckerTests
    {
        private readonly UrlChecker _checker;

        public UrlCheckerTests()
        {
            _checker = new UrlChecker();
        }

        [Fact]
        public void CheckAndReturnValidUrl_ValidUrl_ReturnsUri()
        {
            // Arrange
            var input = "https://example.com";

            // Act
            var result = _checker.CheckAndReturnValidUrl(input);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("https://example.com/", result.ToString());
        }

        [Theory]
        [InlineData("not-a-url")]
        [InlineData("ht!tp:/broken-url")]
        [InlineData("")]
        [InlineData(null)]
        public void CheckAndReturnValidUrl_InvalidUrl_ThrowsInvalidUrlException(string? input)
        {
            // Act & Assert
            Assert.Throws<InvalidUrlException>(() => _checker.CheckAndReturnValidUrl(input));
        }
    }
}
