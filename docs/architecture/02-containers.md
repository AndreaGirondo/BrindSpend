# BlindSpend · Containers (C4 level 2)

```mermaid
%%{init: {'theme':'base','flowchart':{'curve':'basis','nodeSpacing':55,'rankSpacing':85,'padding':22},'themeVariables':{'fontFamily':'-apple-system, Helvetica Neue, Helvetica, sans-serif','fontSize':'15px','lineColor':'#c7c7cc','edgeLabelBackground':'#ffffff','textColor':'#1d1d1f','clusterBkg':'#ffffff','clusterBorder':'#d1d1d6'}}}%%
flowchart LR
  user("User [Person] Tracks spending and asks budget questions in natural language")

  subgraph system["BlindSpend [System]"]
    direction LR
    web("Web app [Container · React, TypeScript] Dashboard, questions, transparency log")
    api("API [Container · ASP.NET Core] Business logic, privacy filter, AI calls")
    db[("Database [Container · PostgreSQL] Transactions, categories, log of what the AI received")]
  end

  bank("Bank aggregator [External system · Tink in V1] Provides accounts and transactions through PSD2 APIs")
  llm("AI model [External system · Ollama locally] Understands questions and categorises spending")

  user -- "Uses [HTTPS]" --> web
  web -- "Calls [JSON/HTTPS]" --> api
  api -- "Reads and writes [EF Core]" --> db
  api -- "Imports transactions [JSON/HTTPS]" --> bank
  api -- "Sends totals only [JSON/HTTP]" --> llm

  subgraph legend["Legend"]
    direction TB
    l1("BlindSpend container")
    l2("Person or external system")
    l3("AI component · filtered data only")
  end

  classDef ext fill:#f5f5f7,stroke:#f5f5f7,color:#1d1d1f
  classDef core fill:#1d1d1f,stroke:#1d1d1f,color:#ffffff
  classDef ai fill:#ffffff,stroke:#0071e3,stroke-width:4px,color:#1d1d1f
  classDef small font-size:12px
  class user,bank,l2 ext
  class web,api,db,l1 core
  class llm,l3 ai
  class l1,l2,l3 small
```
