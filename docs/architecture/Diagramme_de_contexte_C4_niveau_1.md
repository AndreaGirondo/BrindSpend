# BlindSpend · Diagramme de contexte (C4 niveau 1)

```mermaid
%%{init: {'theme':'base','flowchart':{'curve':'basis','nodeSpacing':60,'rankSpacing':90,'padding':22},'themeVariables':{'fontFamily':'-apple-system, Helvetica Neue, Helvetica, sans-serif','fontSize':'15px','lineColor':'#c7c7cc','edgeLabelBackground':'#ffffff','textColor':'#1d1d1f'}}}%%
flowchart LR
  user("Utilisateur [Personne] Suit ses dépenses et interroge son budget en langage naturel")
  app("BlindSpend [Système] Analyse le budget en local, sans exposer les données à l'IA")
  bank("Agrégateur bancaire [Système externe · Tink en V1] Fournit comptes et transactions via les API DSP2")
  llm("IA locale [Système externe · Ollama] Comprend les questions, classe en dernier recours")

  user -- "Pose des questions" --> app
  app -- "Importe les transactions" --> bank
  app -- "Envoie uniquement des données filtrées" --> llm

  subgraph legend["Légende"]
    direction TB
    l1("Système étudié")
    l2("Personne ou système externe")
    l3("Composant d'IA · données filtrées")
  end

  classDef ext fill:#f5f5f7,stroke:#f5f5f7,color:#1d1d1f
  classDef core fill:#1d1d1f,stroke:#1d1d1f,color:#ffffff
  classDef ai fill:#ffffff,stroke:#0071e3,stroke-width:4px,color:#1d1d1f
  class user,bank,l2 ext
  class app,l1 core
  class llm,l3 ai
```