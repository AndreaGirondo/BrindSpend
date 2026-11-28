# BlindSpend · Modèle de données (V1)

```mermaid
erDiagram
  ACCOUNT ||--o{ TRANSACTION : "contient"
  CATEGORY ||--o{ TRANSACTION : "classe"
  CATEGORY ||--o{ CATEGORY : "parent de"
  CATEGORY ||--o{ CATEGORY_RULE : "cible de"
  CATEGORY ||--o{ MCC_MAPPING : "cible de"
  AI_EXCHANGE_LOG }o--o{ TRANSACTION : "agrège"

  ACCOUNT {
    guid Id PK
    string Provider
    string ExternalId
    string Name
    string IbanMasked
    string Currency
  }
  TRANSACTION {
    guid Id PK
    guid AccountId FK
    string Provider
    string ExternalId
    decimal Amount
    string Currency
    date BookingDate
    date ValueDate
    string RawLabel
    string Merchant
    string Mcc
    string ProviderCategory
    string Status
    guid CategoryId FK
    string CategorySource
  }
  CATEGORY {
    guid Id PK
    string Name
    guid ParentId FK
  }
  MCC_MAPPING {
    string Mcc PK
    guid CategoryId FK
  }
  CATEGORY_RULE {
    guid Id PK
    string Pattern
    guid CategoryId FK
  }
  AI_EXCHANGE_LOG {
    guid Id PK
    datetime CreatedAt
    string Question
    string FunctionCalled
    string PayloadSent
  }
```