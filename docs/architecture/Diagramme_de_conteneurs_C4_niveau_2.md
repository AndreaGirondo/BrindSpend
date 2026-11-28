---
title: "BlindSpend · Diagramme de conteneurs (C4 niveau 2)"
---
%%{init: {'theme':'base','flowchart':{'curve':'basis','nodeSpacing':55,'rankSpacing':85,'padding':22},'themeVariables':{'fontFamily':'-apple-system, Helvetica Neue, Helvetica, sans-serif','fontSize':'15px','lineColor':'#c7c7cc','edgeLabelBackground':'#ffffff','textColor':'#1d1d1f','clusterBkg':'#ffffff','clusterBorder':'#d1d1d6'}}}%%
flowchart LR
  user("Utilisateur [Personne] Suit ses dépenses et interroge son budget en langage naturel")

  subgraph system["BlindSpend [Système]"]
    direction LR
    web("Application web [Conteneur · React, TypeScript] Tableau de bord, questions, journal de transparence")
    api("API [Conteneur · ASP.NET Core] Logique métier, filtre de confidentialité, appels à l'IA")
    db[("Base de données [Conteneur · PostgreSQL] Transactions, catégories, journal des envois à l'IA")]
  end

  bank("Agrégateur bancaire [Système externe · Tink en V1] Fournit comptes et transactions via les API DSP2")
  llm("IA locale [Système externe · Ollama] Comprend les questions et catégorise les dépenses")

  user -- "Utilise [HTTPS]" --> web
  web -- "Appelle [JSON/HTTPS]" --> api
  api -- "Lit et écrit [EF Core]" --> db
  api -- "Importe les transactions [JSON/HTTPS]" --> bank
  api -- "Envoie uniquement des totaux [JSON/HTTP local]" --> llm

  subgraph legend["Légende"]
    direction TB
    l1("Conteneur de BlindSpend")
    l2("Personne ou système externe")
    l3("Composant d'IA · données filtrées")
  end

  classDef ext fill:#f5f5f7,stroke:#f5f5f7,color:#1d1d1f
  classDef core fill:#1d1d1f,stroke:#1d1d1f,color:#ffffff
  classDef ai fill:#ffffff,stroke:#0071e3,stroke-width:4px,color:#1d1d1f
  classDef small font-size:12px
  class user,bank,l2 ext
  class web,api,db,l1 core
  class llm,l3 ai
  class l1,l2,l3 small