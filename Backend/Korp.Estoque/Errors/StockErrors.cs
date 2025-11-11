using Korp.Estoque.Responses;

namespace Korp.Estoque.Errors;

public static class StockErrors
{
    public static readonly ApiError ProductNotFound = new(
        "Stock.ProductNotFound",
        "O produto especificado não foi encontrado."
    );

    public static readonly ApiError InsufficientStock = new(
        "Stock.InsufficientStock",
        "O saldo do produto é insuficiente para a operação solicitada."
    );

    public static readonly ApiError StockFailure = new(
        "Stock.StockFailure",
        "Ocorreu um erro inesperado ao acessar o estoque."
    );

    public static readonly ApiError QuantityInvalid = new(
        "Stock.QuantityInvalid",
        "A quantidade especificada deve ser maior ou igual a 0."
    );
}