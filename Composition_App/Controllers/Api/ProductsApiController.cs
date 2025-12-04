using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Composition_App.Data;
using Composition_App.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Composition_App.Controllers.Api
{
    [ApiController]
    [Route("api/products")]
    [Authorize] // (необов'язково через FallbackPolicy, але явно)
    public class ProductsApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsApiController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /api/products?skip=0&limit=20
        [HttpGet]
        public async Task<ActionResult<ProductPageDto>> GetAll([FromQuery] int skip = 0, [FromQuery] int limit = 20)
        {
            if (skip < 0) skip = 0;
            if (limit <= 0) limit = 20;
            if (limit > 100) limit = 100;

            var total = await _context.Products.AsNoTracking().CountAsync();

            var items = await _context.Products
                .AsNoTracking()
                .OrderBy(p => p.Id)
                .Skip(skip)
                .Take(limit)
                .Select(p => new ProductListItemDto
                {
                    Id = p.Id,
                    Sku = p.Sku,
                    Name = p.Name,
                    UnitOfMeasure = p.UnitOfMeasure,
                    StockQuantity = p.StockQuantity,
                    Price = p.Price,
                    ImagePath = p.ImagePath,
                    IsActive = p.IsActive
                })
                .ToListAsync();

            var nextLink = (skip + limit < total)
                ? $"/api/products?skip={skip + limit}&limit={limit}"
                : null;

            return Ok(new ProductPageDto
            {
                Skip = skip,
                Limit = limit,
                Total = total,
                NextLink = nextLink,
                Items = items
            });
        }

        // POST: /api/products
        [HttpPost]
        public async Task<ActionResult<ProductListItemDto>> Create([FromBody] ProductCreateDto dto)
        {
            if ((dto.UnitOfMeasure == UnitOfMeasure.Piece || dto.UnitOfMeasure == UnitOfMeasure.Package)
                && dto.StockQuantity % 1 != 0)
            {
                ModelState.AddModelError(nameof(dto.StockQuantity),
                    "Для поштучних товарів кількість має бути цілим числом.");
                return ValidationProblem(ModelState);
            }

            var product = new Product
            {
                Sku = dto.Sku.Trim(),
                Name = dto.Name.Trim(),
                Description = dto.Description,
                UnitOfMeasure = dto.UnitOfMeasure,
                StockQuantity = dto.StockQuantity,
                Price = dto.Price,
                ImagePath = dto.ImagePath,
                IsActive = dto.IsActive,

                // навчально: валюта фіксована, як і в MVC
                Currency = "UAH",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            var result = new ProductListItemDto
            {
                Id = product.Id,
                Sku = product.Sku,
                Name = product.Name,
                UnitOfMeasure = product.UnitOfMeasure,
                StockQuantity = product.StockQuantity,
                Price = product.Price,
                ImagePath = product.ImagePath,
                IsActive = product.IsActive
            };

            return Created($"/api/products/{product.Id}", result);
        }

        public class ProductCreateDto
        {
            [Required]
            [MaxLength(50)]
            public string Sku { get; set; } = null!;

            [Required]
            [MaxLength(200)]
            public string Name { get; set; } = null!;

            [MaxLength(2000)]
            public string? Description { get; set; }

            [Required]
            public UnitOfMeasure UnitOfMeasure { get; set; }

            [Range(0, 9999999)]
            public decimal StockQuantity { get; set; }

            [Range(0, 9999999)]
            public decimal Price { get; set; }

            public string? ImagePath { get; set; }

            public bool IsActive { get; set; } = true;
        }

        public class ProductUpdateDto
        {
            [Required]
            [MaxLength(50)]
            public string Sku { get; set; } = null!;

            [Required]
            [MaxLength(200)]
            public string Name { get; set; } = null!;

            [MaxLength(2000)]
            public string? Description { get; set; }

            [Required]
            public UnitOfMeasure UnitOfMeasure { get; set; }

            [Range(0, 9999999)]
            public decimal StockQuantity { get; set; }

            [Range(0, 9999999)]
            public decimal Price { get; set; }

            public string? ImagePath { get; set; }

            public bool IsActive { get; set; } = true;
        }

        // GET: /api/products/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductListItemDto>> GetById(int id)
        {
            var item = await _context.Products
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new ProductListItemDto
                {
                    Id = p.Id,
                    Sku = p.Sku,
                    Name = p.Name,
                    UnitOfMeasure = p.UnitOfMeasure,
                    StockQuantity = p.StockQuantity,
                    Price = p.Price,
                    ImagePath = p.ImagePath,
                    IsActive = p.IsActive
                })
                .FirstOrDefaultAsync();

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        // PUT: /api/products/5
        [HttpPut("{id:int}")]
        public async Task<ActionResult<ProductListItemDto>> Update(int id, [FromBody] ProductUpdateDto dto)
        {
            if ((dto.UnitOfMeasure == UnitOfMeasure.Piece || dto.UnitOfMeasure == UnitOfMeasure.Package)
                && dto.StockQuantity % 1 != 0)
            {
                ModelState.AddModelError(nameof(dto.StockQuantity),
                    "Для поштучних товарів кількість має бути цілим числом.");
                return ValidationProblem(ModelState);
            }

            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
                return NotFound();

            product.Sku = dto.Sku.Trim();
            product.Name = dto.Name.Trim();
            product.Description = dto.Description;
            product.UnitOfMeasure = dto.UnitOfMeasure;
            product.StockQuantity = dto.StockQuantity;
            product.Price = dto.Price;
            product.ImagePath = dto.ImagePath;
            product.IsActive = dto.IsActive;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var result = new ProductListItemDto
            {
                Id = product.Id,
                Sku = product.Sku,
                Name = product.Name,
                UnitOfMeasure = product.UnitOfMeasure,
                StockQuantity = product.StockQuantity,
                Price = product.Price,
                ImagePath = product.ImagePath,
                IsActive = product.IsActive
            };

            return Ok(result);
        }

        public class ProductPageDto
        {
            public int Skip { get; set; }
            public int Limit { get; set; }
            public int Total { get; set; }
            public string? NextLink { get; set; }
            public List<ProductListItemDto> Items { get; set; } = new();
        }

        // DELETE: /api/products/5
        // Soft-delete: не видаляємо з БД, а деактивуємо (IsActive=false)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
                return NotFound();

            if (!product.IsActive)
                return NoContent();

            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        public class ProductListItemDto
        {
            public int Id { get; set; }
            public string Sku { get; set; } = null!;
            public string Name { get; set; } = null!;
            public UnitOfMeasure UnitOfMeasure { get; set; }
            public decimal StockQuantity { get; set; }
            public decimal Price { get; set; }
            public string? ImagePath { get; set; }
            public bool IsActive { get; set; }
        }
    }
}
