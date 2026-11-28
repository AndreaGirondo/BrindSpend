# BlindSpend · Séquence : question en langage naturel

```mermaid
sequenceDiagram
  autonumber
  actor U as Utilisateur
  participant W as Application web
  participant A as API
  participant D as Base de données
  participant L as IA locale (Ollama)

  U->>W: « Combien en restos ce mois-ci ? »
  W->>A: POST /api/questions
  activate A
  A->>L: Question + liste des fonctions disponibles
  Note over L: Aucune donnée financière reçue
  L-->>A: Appel de fonction GetSpending("Restaurants", "2026-11")
  A->>D: SUM des transactions filtrées
  D-->>A: 312,40 €
  rect rgb(232, 242, 255)
    Note over A: Filtre de confidentialité : total agrégé, arrondi
    A->>D: Enregistre l'envoi dans le journal
  end
  A->>L: Résultat ≈ 310 €
  L-->>A: Réponse rédigée
  deactivate A
  A-->>W: Réponse + lien vers le journal
  W-->>U: « Environ 310 € en restaurants ce mois-ci »
```