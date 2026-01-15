using CRUD.Models;
using CRUD.Repositories;
using CRUD.Services;
using Moq;
using Xunit;

namespace Demo.Test
{
    public class UnitTest1
    {
        [Fact]

        public async Task GetById_Returns_Product()
        {
            var repo = new Mock<IProductRepository>();
            repo.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(new Product { Id = 1, Name = "Test" });

            var service = new ProductService(repo.Object);

            var result = await service.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal("Test", result.Name);
        }

    }
}