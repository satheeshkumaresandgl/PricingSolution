Pricing Calculator Solution
==========================
Contents:
- backend/ : ASP.NET Core Web API (net8.0) using SQLite
- frontend/: Vite + React + TypeScript minimal UI

How to run backend:
1. Install .NET 8 SDK.
2. cd backend
3. dotnet restore
4. dotnet run
The API will run and create pricing.db in the backend folder. Swagger UI available in development.

Endpoints:
- POST /api/pricing/calculate
  body: { items: [ { sku: string, quantity: number } ] }
- GET /api/pricing/products

How to run frontend (dev server):
1. cd frontend
2. npm install
3. npm run dev
Note: Frontend expects backend at same host; you may run frontend with proxy or enable CORS.

What I implemented:
- DB schema and EF Core models (Product, DiscountRule, DiscountRuleProduct)
- Pricing engine with two rule types: BuyXGetYFree and PercentOff
- Seed data: APPLE (1.00), ORANGE (0.80), BANANA (0.50)
  Rules: B2G1_APPLE and ORANGE_10P (10% off if qty >=5)
- Minimal React UI to edit basket and see pricing results.

You can download the project zip in this directory.
