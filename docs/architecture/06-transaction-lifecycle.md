# BlindSpend · Transaction lifecycle

```mermaid
stateDiagram-v2
  direction LR

  state "Bank status" as Bank {
    [*] --> Pending : Imported as pending
    [*] --> Booked : Imported as booked
    Pending --> Booked : Confirmed by the bank
    Pending --> [*] : Cancelled by the bank
  }

  state "Categorisation" as Cat {
    [*] --> Uncategorised
    Uncategorised --> ByProvider : 1. Aggregator
    Uncategorised --> ByMcc : 2. MCC code
    Uncategorised --> ByRule : 3. User rule
    Uncategorised --> ByML : 4. ML.NET
    Uncategorised --> ByAI : 5. AI model
    Uncategorised --> ByUser : Manual choice
    ByProvider --> ByUser : Correction
    ByMcc --> ByUser : Correction
    ByRule --> ByUser : Correction
    ByML --> ByUser : Correction
    ByAI --> ByUser : Correction
  }

  note right of Cat
    ByUser is final.
    Each correction creates a rule
    and retrains ML.NET.
  end note
```
