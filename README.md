# Coin: Change-Making Service

A small .NET 10 minimal-API microservice that works out the change for a cash purchase, broken down into bills and coins.

It's called by the [Bakery API](https://github.com/skipmarcel/Bakery.Solution) when an order is paid in cash, so it shows one service calling another over REST.

> **Background:** This began in 2023 as a C# console exercise at Epicodus. In 2026 I rebuilt it as a stand-alone web service. The original greedy algorithm and test cases carried over. The rebuild fixed a formatting bug in the output and a crash on non-numeric input, and added bills, input validation and a health check.

## Getting started

**Requirements:** [.NET 10 SDK](https://dotnet.microsoft.com/download)

```bash
git clone https://github.com/skipmarcel/Coin.Solution.git
cd Coin.Solution
dotnet run --project src/Coin.Api      # http://localhost:5253
dotnet test                            # 9 MSTest tests
```

Interactive API docs: **http://localhost:5253/scalar**

**With Docker:**

```bash
docker build -f src/Coin.Api/Dockerfile -t coin-api .
docker run --rm -p 5253:8080 -e ApiDocs__Enabled=true coin-api
```

In the [live Bakery demo](https://github.com/skipmarcel/Bakery.Solution#deployment), Coin runs on Azure Container Apps as an **internal-only** service: Bakery can call it, but the internet can't. Merges to `main` publish a new image to GitHub Container Registry via GitHub Actions.

## API

| Method | Route | Description |
|---|---|---|
| `POST` | `/api/change` | Calculate change and the bills/coins to return |
| `GET` | `/health` | Health check for hosting platforms (Azure, Docker, Kubernetes) |

```http
POST /api/change
{ "amountDue": 13.35, "amountTendered": 50.00 }
```
```json
{
  "change": 36.65,
  "breakdown": [
    { "denomination": "$20 bill", "valueInCents": 2000, "count": 1 },
    { "denomination": "$10 bill", "valueInCents": 1000, "count": 1 },
    { "denomination": "$5 bill",  "valueInCents": 500,  "count": 1 },
    { "denomination": "$1 bill",  "valueInCents": 100,  "count": 1 },
    { "denomination": "Quarter",  "valueInCents": 25,   "count": 2 },
    { "denomination": "Dime",     "valueInCents": 10,   "count": 1 },
    { "denomination": "Nickel",   "valueInCents": 5,    "count": 1 }
  ]
}
```

Invalid requests return `400` with a [ProblemDetails](https://www.rfc-editor.org/rfc/rfc9457) body. This covers underpayment, negative amounts, fractions of a cent, and malformed JSON.

## How it works

- **Greedy algorithm:** take as many of the largest denomination as fit, then move to the next. For US currency this always gives the fewest bills and coins.
- **Whole cents:** all math is done in whole cents (`long`), not fractional dollars, which avoids rounding errors.
- **Validation in two layers:** request attributes (`[Range]`) are checked by .NET 10's built-in minimal-API validation, and business rules (e.g. tendered ≥ due) are enforced in `ChangeCalculator`.

```
src/
  Coin.Core/    ChangeCalculator and denominations (no web dependencies)
  Coin.Api/     Minimal API endpoints, validation, error handling
tests/
  Coin.Tests/   MSTest unit tests
```

## Tech

C# 14 · .NET 10 · ASP.NET Core minimal APIs · OpenAPI + Scalar · MSTest 4 · Docker · GitHub Actions · Azure Container Apps

## Author

Tyler Adams · [github.com/skipmarcel](https://github.com/skipmarcel)

Copyright (c) 2023–2026 Tyler Adams
