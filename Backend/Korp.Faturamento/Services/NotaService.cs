using Korp.Faturamento.Errors;
using Korp.Faturamento.Models;
using Korp.Faturamento.Repositories;
using Korp.Faturamento.Responses;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using System.Net;

namespace Korp.Faturamento.Services;

public class ApiErrorResponse
{
    public string code { get; set; } = string.Empty;
    public string message { get; set; } = string.Empty;
}

public class NotaService(INotaRepository repo, IHttpClientFactory httpFactory)
{
    private readonly HttpClient _http = httpFactory.CreateClient("estoque");

    public record ProductDto(Guid Id, string Codigo, string Descricao, int Saldo);

    public async Task<ApiResponse<NotaFiscal>> Create(NotaFiscal nota)
    {
        nota.Status = "Aberta";
        nota.Impresso = false;

        List<ApiError> errors = [];

        foreach (NotaItem item in nota.Itens)
        {
            ProductDto? product = null;
            try
            {
                HttpResponseMessage resp = await _http.GetAsync($"api/products/{item.ProdutoId}");
                if (resp.StatusCode == HttpStatusCode.NotFound)
                {
                    List<ApiError>? stockErrors = await resp.Content.ReadFromJsonAsync<List<ApiError>>();
                    errors.Add(stockErrors?.First() ?? new ApiError(
                        NoteErrors.StockServiceFailure.Code,
                        $"Falha ao obter o produto {item.ProdutoId} do estoque"));
                    continue;
                }

                product = await resp.Content.ReadFromJsonAsync<ProductDto>();
                if (product == null)
                {
                    errors.Add(new ApiError(
                        NoteErrors.InvalidProductData.Code,
                        $"O produto {item.ProdutoId} retornou dados inválidos do estoque."
                    ));
                    continue;
                }
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                return ApiResponse<NotaFiscal>.Fail([NoteErrors.StockServiceFailure]);
            }

            item.CodigoProduto = product.Codigo;
            item.DescricaoProduto = product.Descricao;

            if (item.Quantidade <= 0)
            {
                errors.Add(new ApiError(
                    NoteErrors.InvalidQuantity.Code,
                    $"A quantidade especificada para o produto {item.DescricaoProduto} deve ser maior do que 0."
                ));
            }
        }

        if (errors.Count > 0)
            return ApiResponse<NotaFiscal>.Fail(errors);

        try
        {
            NotaFiscal createdNota = await repo.AddAsync(nota);
            return ApiResponse<NotaFiscal>.Ok(createdNota);
        }
        catch (InvalidOperationException ex)
        {
            return ApiResponse<NotaFiscal>.Fail([
                new ApiError("Note.NumberAlreadyExists", ex.Message)
            ]);
        }
        catch (Exception)
        {
            return ApiResponse<NotaFiscal>.Fail([
                new ApiError("Note.UnexpectedError", "Ocorreu um erro ao criar a nota fiscal.")
            ]);
        }
    }

    public async Task<ApiResponse<List<NotaFiscal>>> GetAll()
    {
        List<NotaFiscal> notas = await repo.GetAllAsync();
        return ApiResponse<List<NotaFiscal>>.Ok(notas);
    }

    public async Task<ApiResponse<NotaFiscal>> GetById(Guid notaId)
    {
        NotaFiscal? nota = await repo.GetByIdAsync(notaId);
        if (nota == null)
            return ApiResponse<NotaFiscal>.Fail([NoteErrors.NotFound]);

        return ApiResponse<NotaFiscal>.Ok(nota);
    }

    public async Task<ApiResponse<byte[]>> View(Guid notaId)
    {
        var nota = await repo.GetByIdAsync(notaId);
        if (nota == null)
            return ApiResponse<byte[]>.Fail([NoteErrors.NotFound]);

        byte[] pdf = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(40);
                page.Size(PageSizes.A4);

                page.Header()
                    .Text($"Nota Fiscal #{nota.Numeracao}")
                    .FontSize(22)
                    .Bold()
                    .FontColor(Colors.Blue.Medium);

                page.Content().PaddingVertical(10).Column(col =>
                {
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.ConstantColumn(80);
                            c.RelativeColumn(3);
                            c.ConstantColumn(60);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Text("Código").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Text("Descrição").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Text("Quantidade").Bold();
                        });

                        foreach (var item in nota.Itens)
                        {
                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Text(item.CodigoProduto);
                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Text(item.DescricaoProduto ?? item.ProdutoId.ToString());
                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).AlignCenter().Text(item.Quantidade.ToString());
                        }
                    });

                    col.Item().PaddingTop(15).Text($"Status: {nota.Status}")
                       .FontSize(12)
                       .SemiBold();

                    col.Item().AlignRight().Text($"Gerado em {DateTime.Now:dd/MM/yyyy HH:mm}")
                       .FontSize(10)
                       .FontColor(Colors.Grey.Darken1);
                });

                page.Footer()
                    .AlignCenter()
                    .Text("2025 © Korp ERP - Todos os direitos Reservados")
                    .FontSize(10)
                    .FontColor(Colors.Grey.Medium);
            });
        }).GeneratePdf();

        return ApiResponse<byte[]>.Ok(pdf);
    }

    private static readonly object printLock = new();
    public async Task<ApiResponse<byte[]>> Print(Guid notaId)
    {
        NotaFiscal? nota = await repo.GetByIdAsync(notaId);
        if (nota == null)
            return ApiResponse<byte[]>.Fail([NoteErrors.NotFound]);

        lock (printLock)
        {
            if (nota.Status != "Aberta")
                return ApiResponse<byte[]>.Fail([NoteErrors.NotOpen]);

            if (nota.Impresso)
                return ApiResponse<byte[]>.Fail([NoteErrors.AlreadyPrinted]);

            nota.Status = "Fechando";
        }

        List<ApiError> errors = [];

        foreach (NotaItem item in nota.Itens)
        {
            try
            {
                HttpResponseMessage resp = await _http.PatchAsync(
                    $"api/products/{item.ProdutoId}/stock/decrease/{item.Quantidade}",
                    null
                );

                if (!resp.IsSuccessStatusCode)
                {
                    string json = await resp.Content.ReadAsStringAsync();

                    try
                    {
                        var errorsList = System.Text.Json.JsonSerializer.Deserialize<List<ApiErrorResponse>>(json);
                        if (errorsList != null && errorsList.Count > 0)
                        {
                            string mensagem = string.Join("; ", errorsList.Select(e => e.message));

                            errors.Add(new ApiError(
                                "Nota.EstoqueDebitoFalhou",
                                $"Erro ao debitar o produto {item.DescricaoProduto}: {mensagem}"
                            ));
                        }
                        else
                        {
                            errors.Add(new ApiError(
                                "Nota.EstoqueDebitoFalhou",
                                $"Erro ao debitar o produto {item.DescricaoProduto}: {json}"
                            ));
                        }
                    }
                    catch
                    {
                        errors.Add(new ApiError(
                            "Nota.EstoqueDebitoFalhou",
                            $"Erro ao debitar o produto {item.DescricaoProduto}: {json}"
                        ));
                    }
                }


            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                return ApiResponse<byte[]>.Fail([NoteErrors.StockServiceFailure]);
            }
        }

        if (errors.Count > 0)
        {
            nota.Status = "Aberta";
            await repo.UpdateAsync(nota);
            return ApiResponse<byte[]>.Fail(errors);
        }

        nota.Status = "Fechada";
        nota.Impresso = true;
        await repo.UpdateAsync(nota);

        byte[] pdf = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(40);
                page.Size(PageSizes.A4);

                page.Header()
                    .Text($"Nota Fiscal #{nota.Numeracao}")
                    .FontSize(22)
                    .Bold()
                    .FontColor(Colors.Blue.Medium);

                page.Content().PaddingVertical(10).Column(col =>
                {
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.ConstantColumn(80);
                            c.RelativeColumn(3);
                            c.ConstantColumn(60);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Text("Código").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Text("Descrição").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Text("Quantidade").Bold();
                        });

                        foreach (var item in nota.Itens)
                        {
                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Text(item.CodigoProduto);
                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Text(item.DescricaoProduto ?? item.ProdutoId.ToString());
                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).AlignCenter().Text(item.Quantidade.ToString());
                        }
                    });

                    col.Item().PaddingTop(15).Text($"Status: {nota.Status}")
                       .FontSize(12)
                       .SemiBold();

                    col.Item().AlignRight().Text($"Gerado em {DateTime.Now:dd/MM/yyyy HH:mm}")
                       .FontSize(10)
                       .FontColor(Colors.Grey.Darken1);
                });

                page.Footer()
                    .AlignCenter()
                    .Text("2025 © Korp ERP - Todos os direitos Reservados")
                    .FontSize(10)
                    .FontColor(Colors.Grey.Medium);
            });
        }).GeneratePdf();

        return ApiResponse<byte[]>.Ok(pdf);
    }
}