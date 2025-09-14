using Moq;
using UrlShortener.DAL.Interfaces;
using UrlShortener.DAL.Models;

namespace UrlShortener.Tests
{
    public class UrlRepositoryTests
    {
        private readonly Mock<IUrlRepository> urlRepository;

        public UrlRepositoryTests()
        {
            urlRepository = new Mock<IUrlRepository>();
        }

        [Fact]
        public void UrlRepository_GetAll_ReturnsData()
        {
            // Arrange
            urlRepository.Setup(x => x.GetAllEntities()).Returns(GetUrls());
            var expected = GetUrls();

            // Act
            var actual = urlRepository.Object.GetAllEntities().ToList();

            // Assert
            Assert.NotNull(actual);
            Assert.Equal(expected.Length, actual.Count);
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.Equal(expected[i].Id, actual[i].Id);
                Assert.Equal(expected[i].OriginalUrl, actual[i].OriginalUrl);
                Assert.Equal(expected[i].ShortedUrl, actual[i].ShortedUrl);
            }
        }

        [Theory]
        [MemberData(nameof(UrlTestData))]
        public async Task UrlRepository_GetById_ReturnsCorrectData(int id, UrlEntity expected)
        {
            // Arrange
            urlRepository.Setup(x => x.GetByIdEntityAsync(id)).ReturnsAsync(expected);

            // Act
            var actual = await urlRepository.Object.GetByIdEntityAsync(id);

            // Assert
            Assert.NotNull(actual);
            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.OriginalUrl, actual.OriginalUrl);
            Assert.Equal(expected.ShortedUrl, actual.ShortedUrl);
        }

        [Fact]
        public async Task UrlRepository_Add_AddedEntity()
        {
            // Arrange
            var url = new UrlEntity { Id = 4, OriginalUrl = "https://test.com", ShortedUrl = "t" };

            // Act
            await urlRepository.Object.AddEntityAsync(url);

            // Assert
            urlRepository.Verify(x => x.AddEntityAsync(It.IsAny<UrlEntity>()), Times.Once);
        }

        [Fact]
        public async Task UrlRepository_Delete_DeletedEntity()
        {
            // Act
            await urlRepository.Object.DeleteEntityByIdAsync(1);

            // Assert
            urlRepository.Verify(x => x.DeleteEntityByIdAsync(1), Times.Once);
        }

        [Fact]
        public void UrlRepository_GetAll_ReturnsEmpty_WhenNoData()
        {
            // Arrange
            urlRepository.Setup(x => x.GetAllEntities()).Returns(new List<UrlEntity>());

            // Act
            var actual = urlRepository.Object.GetAllEntities();

            // Assert
            Assert.Empty(actual);
        }

        public static IEnumerable<object[]> UrlTestData()
        {
            yield return new object[] { 1, GetUrls()[0] };
            yield return new object[] { 2, GetUrls()[1] };
            yield return new object[] { 3, GetUrls()[2] };
        }

        private static UrlEntity[] GetUrls()
        {
            return new[]
            {
                new UrlEntity { Id = 1, OriginalUrl = "https://google.com", ShortedUrl = "g" },
                new UrlEntity { Id = 2, OriginalUrl = "https://microsoft.com", ShortedUrl = "ms" },
                new UrlEntity { Id = 3, OriginalUrl = "https://github.com", ShortedUrl = "gh" },
            };
        }
    }
}
