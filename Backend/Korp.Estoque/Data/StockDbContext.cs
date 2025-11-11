using Microsoft.EntityFrameworkCore;
using Korp.Estoque.Models;

namespace Korp.Estoque.Data;

public class StockDbContext(DbContextOptions<StockDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; } = null!;
}