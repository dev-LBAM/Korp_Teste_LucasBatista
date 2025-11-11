using Korp.Faturamento.Data;
using Korp.Faturamento.Models;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;

namespace Korp.Faturamento.Repositories;

public interface INotaRepository
{
    Task<NotaFiscal> AddAsync(NotaFiscal nota);
    Task<List<NotaFiscal>> GetAllAsync();
    Task<NotaFiscal?> GetByIdAsync(Guid id);
    Task UpdateAsync(NotaFiscal nota);
}

public class NotaRepository(FaturamentoDbContext db) : INotaRepository
{
    private static readonly object numeracaoLock = new();

    public async Task<NotaFiscal> AddAsync(NotaFiscal nota)
    {
        if (!string.IsNullOrWhiteSpace(nota.Numeracao))
        {
            bool exists = await db.Notas.AnyAsync(n => n.Numeracao == nota.Numeracao);
            if (exists)
                throw new InvalidOperationException($"Já existe uma nota com a numeração {nota.Numeracao}.");
        }
        else
        {
            lock (numeracaoLock)
            {
                int count = db.Notas.Count();
                nota.Numeracao = $"NF{count + 1:D6}";
            }
        }

        db.Notas.Add(nota);
        await db.SaveChangesAsync();
        return nota;
    }


    public async Task<List<NotaFiscal>> GetAllAsync()
    {
        return await db.Notas
            .Include(n => n.Itens)
            .ToListAsync();
    }

    public async Task<NotaFiscal?> GetByIdAsync(Guid id)
    {
        return await db.Notas
            .Include(n => n.Itens)
            .FirstOrDefaultAsync(n => n.Id == id);
    }

    public async Task UpdateAsync(NotaFiscal nota)
    {
        db.Notas.Update(nota);
        await db.SaveChangesAsync();
    }
}
