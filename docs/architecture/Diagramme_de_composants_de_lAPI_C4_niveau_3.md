# BlindSpend · Composants de l'API (C4 niveau 3)

```mermaid
%%{init: {'theme':'base','flowchart':{'curve':'basis','nodeSpacing':45,'rankSpacing':70,'padding':18},'themeVariables':{'fontFamily':'-apple-system, Helvetica Neue, Helvetica, sans-serif','fontSize':'14px','lineColor':'#c7c7cc','edgeLabelBackground':'#ffffff','textColor':'#1d1d1f','clusterBkg':'#ffffff','clusterBorder':'#d1d1d6'}}}%%
flowchart LR
  web("Application web [Conteneur · React, TypeScript]")

  subgraph api["API [Conteneur · ASP.NET Core]"]
    direction LR
    ctrlQ("QuestionsController [Contrôleur REST] Reçoit les questions")
    ctrlS("SyncController [Contrôleur REST] Lance l'import")
    ctrlT("TransactionsController [Contrôleur REST] Liste et corrige")
    assistant("AssistantService [Microsoft.Extensions.AI] Orchestre l'appel de fonctions")
    functions("BudgetFunctions [Fonctions C# typées] Seules actions permises à l'IA")
    sync("SyncService [Service C#] Importe et dédoublonne")
    categ("CategorizationService [Service C#] Agrégateur → MCC → règles → ML.NET → IA")
    ml("MlClassifier [ML.NET] Classifie en local")
    provider("IBankDataProvider [Interface C#] TinkProvider, FakeDataProvider")
    privacy("PrivacyFilter [Service C#] Agrège, arrondit, anonymise")
    journal("TransparencyLogger [Service C#] Enregistre chaque envoi")
    chat("IChatClient [Microsoft.Extensions.AI] Client Ollama interchangeable")
    dbctx("AppDbContext [EF Core] Accès aux données")
  end

  db[("Base de données [PostgreSQL]")]
  bank("Agrégateur bancaire [Tink en V1]")
  llm("IA locale [Ollama]")

  web -- "JSON/HTTPS" --> ctrlQ & ctrlS & ctrlT
  ctrlQ -- "Transmet" --> assistant
  assistant -- "Exécute l'appel" --> functions
  functions -- "Calcule les totaux" --> dbctx
  functions -- "Résultat brut" --> privacy
  assistant -- "Question" --> privacy
  ctrlS -- "Lance" --> sync
  sync -- "Récupère" --> provider
  sync -- "Enregistre" --> dbctx
  sync -- "Fait classer" --> categ
  ctrlT -- "Lit, corrige" --> dbctx
  categ -- "MCC et règles" --> dbctx
  categ -- "Cas non résolus" --> ml
  categ -- "Dernier recours" --> privacy
  privacy -- "Journalise" --> journal
  privacy -- "Seul passage vers l'IA" --> chat
  journal -- "Écrit" --> dbctx
  provider -- "JSON/HTTPS" --> bank
  chat -- "HTTP local" --> llm
  dbctx -- "SQL" --> db

  subgraph legend["Légende"]
    direction TB
    l1("Composant de l'API")
    l2("Conteneur ou système externe")
    l3("Contrôle de confidentialité")
  end

  classDef ext fill:#f5f5f7,stroke:#f5f5f7,color:#1d1d1f
  classDef core fill:#1d1d1f,stroke:#1d1d1f,color:#ffffff
  classDef guard fill:#ffffff,stroke:#0071e3,stroke-width:4px,color:#1d1d1f
  class web,db,bank,llm,l2 ext
  class ctrlQ,ctrlS,ctrlT,assistant,functions,sync,categ,ml,provider,journal,chat,dbctx,l1 core
  class privacy,l3 guard
```