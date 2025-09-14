using Moq;
using UrlShortener.DAL.Interfaces;
using UrlShortener.DAL.Models;
using UrlShortener.DAL.Repository;

namespace UrlShortener.Tests
{
    public class UrlDetailsRepositoryTests
    {
        private static Mock<IUrlDetailsRepository> urlDetailsRepository;

        static UrlDetailsRepositoryTests()
        {
            urlDetailsRepository = new Mock<IUrlDetailsRepository>();
        }

        [Fact]
        public async Task UrlDetailsRepository_Add_AddedEntity()
        {
            // Arrange
            var details = new UrlDetailsEntity
            {
                UrlId = 1,
                CreatedBy = "tester"
            };

            // Act
            await urlDetailsRepository.Object.AddEntityAsync(details);

            // Assert
            urlDetailsRepository.Verify(r => r.AddEntityAsync(It.IsAny<UrlDetailsEntity>()), Times.Once);
        }

        [Fact]
        public async Task UrlDetailsRepository_GetById_ReturnsEntity()
        {
            // Arrange
            var expected = new UrlDetailsEntity
            {
                UrlId = 5,
                CreatedBy = "admin",
                ClickCount = 10,
                CreatedAt = DateTime.UtcNow
            };

            urlDetailsRepository.Setup(r => r.GetByIdEntityAsync(5)).ReturnsAsync(expected);

            // Act
            var actual = await urlDetailsRepository.Object.GetByIdEntityAsync(5);

            // Assert
            Assert.NotNull(actual);
            Assert.Equal(expected.UrlId, actual.UrlId);
            Assert.Equal(expected.CreatedBy, actual.CreatedBy);
            Assert.Equal(expected.ClickCount, actual.ClickCount);
            Assert.Equal(expected.CreatedAt, actual.CreatedAt);
        }

        [Fact]
        public async Task UrlDetailsRepository_GetById_ReturnsNull_WhenNotFound()
        {
            // Arrange
            urlDetailsRepository.Setup(r => r.GetByIdEntityAsync(It.IsAny<int>()))
                                .ReturnsAsync((UrlDetailsEntity)null!);

            // Act
            var result = await urlDetailsRepository.Object.GetByIdEntityAsync(99);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task UrlDetailsRepository_Add_CalledMultipleTimes()
        {
            urlDetailsRepository.Invocations.Clear();
            // Arrange
            var entity1 = new UrlDetailsEntity { UrlId = 1, CreatedBy = "u1" };
            var entity2 = new UrlDetailsEntity { UrlId = 2, CreatedBy = "u2" };

            // Act
            await urlDetailsRepository.Object.AddEntityAsync(entity1);
            await urlDetailsRepository.Object.AddEntityAsync(entity2);

            // Assert
            urlDetailsRepository.Verify(r => r.AddEntityAsync(It.IsAny<UrlDetailsEntity>()), Times.Exactly(2));
        }

        [Fact]
        public async Task UrlDetailsRepository_GetById_CalledExactlyOnce()
        {
            // Arrange
            var entity = new UrlDetailsEntity { UrlId = 10, CreatedBy = "tester" };
            urlDetailsRepository.Setup(r => r.GetByIdEntityAsync(10)).ReturnsAsync(entity);

            // Act
            var result = await urlDetailsRepository.Object.GetByIdEntityAsync(10);

            // Assert
            urlDetailsRepository.Verify(r => r.GetByIdEntityAsync(10), Times.Once);
            Assert.Equal(10, result.UrlId);
        }
    }
}
