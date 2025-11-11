## How to run (development)

```
git clone https://github.com/dev-LBAM/Korp_Teste_LucasBatista.git
cd Korp_Teste_LucasBatista
```

Open three terminals:

# Microservice responsible for inventory management
Terminal 1 (Estoque):
```
cd Korp_Teste_LucasBatista/Backend/Korp.Estoque
dotnet restore
dotnet run --urls "http://localhost:5001"
```

# Microservice responsible for issuing invoices
Terminal 2 (Faturamento):
```
cd Korp_Teste_LucasBatista/Backend/Korp.Faturamento
dotnet restore
dotnet run --urls "http://localhost:5002"
```

# Angular application for user interface.
Terminal 3 (Frontend):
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
- POST /api/products/{id}/stock/decrease/{quantidade}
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
