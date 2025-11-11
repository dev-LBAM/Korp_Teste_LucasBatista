using Korp.Faturamento.Responses;

namespace Korp.Faturamento.Errors;

public static class NoteErrors
{
    public static readonly ApiError InvalidQuantity = new(
        "Note.InvalidQuantity", 
        "A quantidade especificada deve ser maior que 0.");
    
    public static readonly ApiError NotFound = new(
        "Note.NotFound", 
        "Nota não encontrada.");
    
    public static readonly ApiError AlreadyPrinted = new(
        "Note.AlreadyPrinted", 
        "Nota já foi impressa.");
    
    public static readonly ApiError NotOpen = new(
        "Note.NotOpen", 
        "Nota não está aberta.");
    
    public static readonly ApiError StockServiceFailure = new(
        "Note.StockServiceFailure", 
        "Falha ao comunicar com o serviço de estoque.");
    
    public static readonly ApiError InvalidProductData = new(
        "Note.InvalidProductData", 
        "O produto retornou dados inválidos do estoque.");
}
