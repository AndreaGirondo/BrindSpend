# BlindSpend · Architecture

This folder documents the architecture of BlindSpend, a privacy-first AI budgeting app.
All diagrams are written in [Mermaid](https://mermaid.js.org/) ("diagrams as code"): they are versioned with the source, reviewed in pull requests and rendered directly by GitHub.

## Core principle

> **The AI never sees raw bank data.**

The language model only understands the question and chooses which function to call. The .NET API runs the calculation on its own database, and only a filtered result is sent back to the model.

| Level | What the AI can see |
|---|---|
| **Always** | The user's question, the category list, the functions it is allowed to call |
| **Filtered** | Aggregated, rounded totals (e.g. "≈ 310 € on restaurants"), every send recorded in the transparency log |
| **Never** | Individual transactions, exact amounts, IBANs, names, raw bank labels, real balance |

**Single, documented exception:** when a merchant cannot be categorised by any other means (see the categorisation chain below), the model receives the merchant name alone — no amount, no date, no link to a transaction.

## Diagrams

Read them in order, from the widest view to the most detailed.

| # | Diagram | What it shows | Read it when… |
|---|---|---|---|
| 1 | [Context (C4 level 1)](./01-context.md) | BlindSpend as a single box, with the user, the bank aggregator and the local AI around it | You discover the project |
| 2 | [Containers (C4 level 2)](./02-containers.md) | The React app, the ASP.NET Core API, the PostgreSQL database and how they communicate | You need to know what runs where |
| 3 | [API components (C4 level 3)](./03-components.md) | Controllers, services, providers and the `PrivacyFilter`, the only path to the AI | You work on the API code |
| 4 | [Sequence: natural-language question](./04-sequence-question.md) | The full path of "How much did I spend on restaurants?", from the UI to the AI and back | You work on the assistant or the privacy filter |
| 5 | [Data model (V1)](./05-data-model.md) | Entities `Account`, `Transaction`, `Category`, `CategoryRule`, `MccMapping`, `AiExchangeLog` | You touch the database or EF Core |
| 6 | [Transaction lifecycle](./06-transaction-lifecycle.md) | Bank status (`Pending` → `Booked`) and the categorisation states | You work on sync or categorisation |

## Key decisions

- **Clean Architecture** — four projects: `Domain` → `Application` → `Infrastructure` → `Api`. The domain depends on nothing.
- **Interchangeable bank provider** — the app only knows `IBankDataProvider`. V1 uses the Tink sandbox (`TinkProvider`) and fake demo data (`FakeDataProvider`); no Tink type ever leaves its provider.
- **AI behind an abstraction** — the model is reached through `IChatClient` (Microsoft.Extensions.AI): Ollama locally, an Azure-hosted model in production, swapped by configuration without touching business code.
- **One gateway to the AI** — `PrivacyFilter` is the only class that depends on `IChatClient` (a reflection test fails the build otherwise). Budget functions return exact results; `PrivacyFilter.ToModelPayload` is the single place where they become rounded text for the model, and `TransparencyLogger` records every send *before* it happens. Transactions without a merchant name (e.g. a private landlord) are never sent, even for categorisation.
- **Aspire for local orchestration** — `BlindSpend.AppHost` starts PostgreSQL and the API with the right configuration; `BlindSpend.ServiceDefaults` adds OpenTelemetry and health checks. It changes how the containers are run, not the containers themselves (see diagram 2).
- **Local-first, Azure-ready** — every external service sits behind an Application interface and nothing is hard-coded, so moving to Azure only adds Infrastructure implementations.
- **Typed function calling, no generated SQL** — the model can only call C# functions such as `GetSpending(category, period)`.
- **Money as `decimal`** — never `double`; negative amounts are expenses, positive amounts are income.
- **Deduplication** — a transaction is unique by `Provider` + `ExternalId`.
- **Categorisation chain** — the first level that answers wins:
  1. category provided by the aggregator
  2. MCC code (card merchant category)
  3. user rules (e.g. `CARREFOUR` → Groceries)
  4. ML.NET classifier
  5. AI model, as a last resort (merchant name only)
  
  A category chosen by the user (`CategorySource = User`) is final and is never overwritten.

## Conventions

- Diagrams follow the [C4 model](https://c4model.com/): every element has a name, a type and a short description; every arrow has a verb (and a protocol from level 2).
- Colour code, shared by all diagrams:
  - **black** — part of BlindSpend
  - **light grey** — person or external system
  - **blue border** — privacy checkpoint / AI receiving filtered data only
- Arrows in sequence diagrams: solid = call, dashed = response (UML).

## Editing the diagrams

Each file contains one ` ```mermaid ` block. To preview locally:

- **Visual Studio 2026** — open the file and use *Split Preview* (no extension needed).
- **VS Code** — `Ctrl+Shift+V` (Mermaid is rendered natively).
- **Online** — paste the block into [mermaid.live](https://mermaid.live).

When the architecture changes, update the diagram in the same pull request as the code.
