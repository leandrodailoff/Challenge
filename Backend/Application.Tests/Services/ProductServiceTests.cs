using Xunit;
using Moq;
using Application.Services;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _mockRepository;
        private readonly Mock<ICategoryRepository> _mockCategoryRepo;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _mockRepository = new Mock<IProductRepository>();
            _mockCategoryRepo = new Mock<ICategoryRepository>();
            _service = new ProductService(_mockRepository.Object, _mockCategoryRepo.Object);
        }

        [Fact]
        public async Task GetAllProducts_ShouldReturnListOfProducts()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Test Product 1", Description = "Desc 1", Image = "img1.jpg" },
                new Product { Id = 2, Name = "Test Product 2", Description = "Desc 2", Image = "img2.jpg" }
            };

            _mockRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(products);

            var result = (await _service.GetAllAsync()).ToList();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Equal("Test Product 1", result[0].Name);
            Assert.Equal("Desc 1", result[0].Description);
            Assert.Equal("img1.jpg", result[0].Image);
            Assert.Equal("Test Product 2", result[1].Name);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnCorrectProduct()
        {
            var product = new Product { Id = 1, Name = "Single Product" };
            _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);

            var result = await _service.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Single Product", result.Name);
        }

        [Fact]
        public async Task CreateAsync_ShouldAddProduct()
        {
            var createDto = new Application.DTOs.ProductCreateDto
            {
                Name = "New Product",
                Description = "Description",
                Image = "img.jpg",
                CategoryIds = new List<int> { 1 }
            };

            var createdProduct = new Product
            {
                Id = 99,
                Name = createDto.Name,
                Description = createDto.Description,
                Image = createDto.Image
            };

            _mockRepository.Setup(r => r.AddAsync(It.IsAny<Product>()))
                           .ReturnsAsync(createdProduct);

            _mockCategoryRepo.Setup(r => r.GetByIdsAsync(It.IsAny<List<int>>()))
                             .ReturnsAsync(new List<Category> { new Category { Id = 1, Name = "TestCat" } });


            var result = await _service.CreateAsync(createDto);

            Assert.NotNull(result);
            Assert.Equal("New Product", result.Name);
            Assert.Equal("Description", result.Description);
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldCallRepositoryDelete()
        {
            var id = 5;

            _mockRepository.Setup(r => r.GetByIdAsync(id))
                           .ReturnsAsync(new Product { Id = id, Name = "ToDelete" });

            _mockRepository.Setup(r => r.DeleteAsync(id))
                           .Returns(Task.CompletedTask);

            await _service.DeleteAsync(id);

            _mockRepository.Verify(r => r.DeleteAsync(id), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_ShouldThrow_WhenCategoryDoesNotExist()
        {
            var createDto = new Application.DTOs.ProductCreateDto
            {
                Name = "Invalid Product",
                CategoryIds = new List<int> { 999 }
            };

            _mockCategoryRepo
                .Setup(r => r.GetByIdsAsync(It.IsAny<List<int>>()))
                .ReturnsAsync(new List<Category>());

            var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
                _service.CreateAsync(createDto)
            );

            Assert.Equal("Una o más categorías no existen.", ex.Message);
        }


        [Fact]
        public async Task DeleteAsync_ShouldNotCallDelete_WhenProductNotFound()
        {
            var id = 10;
            _mockRepository.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Product)null);

            await _service.DeleteAsync(id);

            _mockRepository.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
        }


    }
}
