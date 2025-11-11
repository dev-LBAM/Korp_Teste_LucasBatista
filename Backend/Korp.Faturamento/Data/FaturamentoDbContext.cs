using Microsoft.EntityFrameworkCore;
using Korp.Faturamento.Models;

namespace Korp.Faturamento.Data;

public class FaturamentoDbContext(DbContextOptions<FaturamentoDbContext> options) : DbContext(options)
{
    public DbSet<NotaFiscal> Notas { get; set; } = null!;
}