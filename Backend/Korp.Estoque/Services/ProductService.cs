using Korp.Estoque.Models;
using Korp.Estoque.Repositories;
using Korp.Estoque.Responses;
using Korp.Estoque.Errors;

namespace Korp.Estoque.Services;

public class ProductService(IProductRepository repo)
{
    public Task<List<Product>> GetAll() => repo.GetAllAsync();

    public async Task<ApiResponse<Product>> CreateAsync(Product product)
    {
        if (product.Saldo < 0)
            return ApiResponse<Product>.Fail([StockErrors.QuantityInvalid]);

        try
        {

            Product created = await repo.AddAsync(product);
            return ApiResponse<Product>.Ok(created);
        }
        catch (InvalidOperationException ex)
        {
            return ApiResponse<Product>.Fail([
                new ApiError("Product.CodeAlreadyExists", ex.Message)
            ]);
        }
        catch (Exception)
        {
            return ApiResponse<Product>.Fail([
                new ApiError("Product.CodeAlreadyExists", "Ocorreu um erro ao criar o Produto.")
            ]);
        }
    }

    public async Task<ApiResponse<Product>> GetByIdAsync(Guid id)
    {
        Product? product = await repo.GetByIdAsync(id);
        if (product == null)
            return ApiResponse<Product>.Fail([StockErrors.ProductNotFound]);

        return ApiResponse<Product>.Ok(product);
    }

    private static readonly object stockLock = new();
    public async Task<ApiResponse<bool>> DecreaseStockAsync(Guid productId, int quantity)
    {
        if(quantity <= 0)
            return ApiResponse<bool>.Fail([StockErrors.QuantityInvalid]);

        Product? product = await repo.GetByIdAsync(productId);
        if (product == null)
            return ApiResponse<bool>.Fail([StockErrors.ProductNotFound]);

        lock (stockLock)
        {
            if (product.Saldo < quantity)
                return ApiResponse<bool>.Fail([StockErrors.InsufficientStock]);

            product.Saldo -= quantity;
        }

        await repo.UpdateAsync(product);
        return ApiResponse<bool>.Ok(true);
    }
}