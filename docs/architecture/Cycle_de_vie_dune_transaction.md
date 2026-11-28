# BlindSpend · Cycle de vie d'une transaction

```mermaid
stateDiagram-v2
  direction LR

  state "Statut bancaire" as Bank {
    [*] --> Pending : Importée en attente
    [*] --> Booked : Importée comptabilisée
    Pending --> Booked : Confirmée par la banque
    Pending --> [*] : Annulée par la banque
  }

  state "Catégorisation" as Cat {
    [*] --> Uncategorized
    Uncategorized --> ByProvider : 1. Agrégateur
    Uncategorized --> ByMcc : 2. Code MCC
    Uncategorized --> ByRule : 3. Règle
    Uncategorized --> ByMl : 4. ML.NET
    Uncategorized --> ByAI : 5. IA locale
    Uncategorized --> ByUser : Choix manuel
    ByProvider --> ByUser : Correction
    ByMcc --> ByUser : Correction
    ByRule --> ByUser : Correction
    ByMl --> ByUser : Correction
    ByAI --> ByUser : Correction
  }

  note right of Cat
    ByUser est définitif.
    Chaque correction crée une règle
    et réentraîne ML.NET.
  end note
```