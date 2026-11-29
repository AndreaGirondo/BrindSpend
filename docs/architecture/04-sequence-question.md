# BlindSpend · Sequence: natural-language question

```mermaid
sequenceDiagram
  autonumber
  actor U as User
  participant W as Web app
  participant A as API
  participant D as Database
  participant L as AI model (Ollama)

  U->>W: "How much on restaurants this month?"
  W->>A: POST /api/questions
  activate A
  A->>L: Question + list of available functions
  Note over L: No financial data received
  L-->>A: Function call GetSpending("Restaurants", "2026-11")
  A->>D: SUM of matching transactions
  D-->>A: €312.40
  rect rgb(232, 242, 255)
    Note over A: Privacy filter: aggregated, rounded total
    A->>D: Records the send in the transparency log
  end
  A->>L: Result ≈ €310
  L-->>A: Written answer
  deactivate A
  A-->>W: Answer + link to the log entry
  W-->>U: "About €310 on restaurants this month"
```
