using Microsoft.EntityFrameworkCore;
using Korp.Estoque.Data;
using Korp.Estoque.Models;

namespace Korp.Estoque.Repositories;

public interface IProductRepository
{
    Task<Product> AddAsync(Product product);
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(Guid id);
    Task<Product?> GetByCodigoAsync(string codigo);
    Task UpdateAsync(Product product);
}

public class ProductRepository(StockDbContext db) : IProductRepository
{
    private static readonly object codeLock = new();
    public async Task<Product> AddAsync(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Codigo))
        {
            lock (codeLock)
            {
                int count = db.Products.Count();
                product.Codigo = $"P{count + 1:D6}";
            }
        }
        if (!string.IsNullOrWhiteSpace(product.Codigo))
        {
            bool exists = await db.Products.AnyAsync(n => n.Codigo == product.Codigo);
            if (exists)
                throw new InvalidOperationException($"Já existe um produto com o código {product.Codigo}.");
        }
        else
        {
            lock (codeLock)
            {
                int count = db.Products.Count();
                product.Codigo = $"P{count + 1:D6}";
            }
        }
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return product;
    }


    public async Task UpdateAsync(Product product)
    {
        db.Products.Update(product);
        await db.SaveChangesAsync();
    }

    public Task<List<Product>> GetAllAsync() => 
        db.Products.ToListAsync();

    public Task<Product?> GetByIdAsync(Guid id) => 
        db.Products.FindAsync(id).AsTask();

    public Task<Product?> GetByCodigoAsync(string codigo) =>
        db.Products.FirstOrDefaultAsync(p => p.Codigo == codigo);
}