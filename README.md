## How to run

```
git clone https://github.com/dev-LBAM/Korp_Teste_LucasBatista.git
```

Terminal 1 (Estoque):
- Microservice responsible for inventory management.
```
cd Korp_Teste_LucasBatista/Backend/Korp.Estoque
dotnet restore
dotnet run --urls "http://localhost:5001"
```

Terminal 2 (Faturamento):
- Microservice responsible for issuing invoice
```
cd Korp_Teste_LucasBatista/Backend/Korp.Faturamento
dotnet restore
dotnet run --urls "http://localhost:5002"
```

Terminal 3 (Frontend):
- Angular application for user interface
```
cd Korp_Teste_LucasBatista/Frontend
npm install
ng serve --port 4200
```

✔️✔️✔️ Now just access the application on http://localhost:4200 ✔️✔️✔️

- Korp.Estoque => runs on http://localhost:5001
- Korp.Faturamento => runs on http://localhost:5002
- Frontend => runs on http://localhost:4200

## Endpoints overview

Estoque:
- POST /api/products
- GET /api/products
- GET /api/products/{id}
- POST /api/products/{id}/stock/decrease/{quantity}
    - http://localhost:5001/swagger

Faturamento:
- POST /api/invoices
- GET /api/invoices
- GET /api/invoices/{id}
- POST /api/invoices/{id}/print
- POST /api/invoices/{id}/view
    - http://localhost:5002/swagger

## Notes

- Uses EF Core InMemory (no external DB required)