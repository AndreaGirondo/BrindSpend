# BlindSpend · System context (C4 level 1)

```mermaid
%%{init: {'theme':'base','flowchart':{'curve':'basis','nodeSpacing':60,'rankSpacing':90,'padding':22},'themeVariables':{'fontFamily':'-apple-system, Helvetica Neue, Helvetica, sans-serif','fontSize':'15px','lineColor':'#c7c7cc','edgeLabelBackground':'#ffffff','textColor':'#1d1d1f'}}}%%
flowchart LR
  user("User [Person] Tracks spending and asks budget questions in natural language")
  app("BlindSpend [System] Analyses the budget without exposing data to the AI")
  bank("Bank aggregator [External system · Tink in V1] Provides accounts and transactions through PSD2 APIs")
  llm("AI model [External system · Ollama locally] Understands questions, categorises as a last resort")

  user -- "Asks questions" --> app
  app -- "Imports transactions" --> bank
  app -- "Sends filtered data only" --> llm

  subgraph legend["Legend"]
    direction TB
    l1("System in scope")
    l2("Person or external system")
    l3("AI component · filtered data only")
  end

  classDef ext fill:#f5f5f7,stroke:#f5f5f7,color:#1d1d1f
  classDef core fill:#1d1d1f,stroke:#1d1d1f,color:#ffffff
  classDef ai fill:#ffffff,stroke:#0071e3,stroke-width:4px,color:#1d1d1f
  class user,bank,l2 ext
  class app,l1 core
  class llm,l3 ai
```
