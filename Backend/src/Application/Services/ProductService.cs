using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepo;
    private readonly ICategoryRepository _categoryRepo;

    public ProductService(IProductRepository productRepo, ICategoryRepository categoryRepo)
    {
        _productRepo = productRepo;
        _categoryRepo = categoryRepo;
    }

    public async Task<IEnumerable<ProductDto>> GetAllAsync()
    {
        var products = await _productRepo.GetAllAsync();

        return products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Image = p.Image
        });
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _productRepo.GetByIdAsync(id);
        if (product == null) return null;

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Image = product.Image
        };
    }

    public async Task<ProductDto> CreateAsync(ProductCreateDto dto)
    {
        if (dto.CategoryIds == null || !dto.CategoryIds.Any())
            throw new ArgumentException("El producto debe tener al menos una categoría.");

        var categories = await _categoryRepo.GetByIdsAsync(dto.CategoryIds);

        if (categories.Count() != dto.CategoryIds.Count)
            throw new ArgumentException("Una o más categorías no existen.");

        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Image = dto.Image,
            ProductCategories = categories
                .Select(c => new ProductCategory { CategoryId = c.Id })
                .ToList()
        };

        var created = await _productRepo.AddAsync(product);

        return new ProductDto
        {
            Id = created.Id,
            Name = created.Name,
            Description = created.Description,
            Image = created.Image
        };
    }

    public async Task UpdateAsync(int id, ProductCreateDto dto)
    {
        var product = await _productRepo.GetByIdAsync(id);
        if (product == null) throw new KeyNotFoundException($"Product {id} not found.");

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Image = dto.Image;

        product.ProductCategories.Clear();

        if (dto.CategoryIds != null && dto.CategoryIds.Any())
        {
            var categories = await _categoryRepo.GetByIdsAsync(dto.CategoryIds);
            foreach (var cat in categories)
            {
                product.ProductCategories.Add(new ProductCategory
                {
                    Product = product,
                    Category = cat
                });
            }
        }

        await _productRepo.UpdateAsync(product);
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _productRepo.GetByIdAsync(id);
        if (product == null) return;

        product.ProductCategories.Clear();
        await _productRepo.DeleteAsync(id);
    }
}
