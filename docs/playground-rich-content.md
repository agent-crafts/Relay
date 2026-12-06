# Playground rich content QA

No agent tools are required. Ask an active agent to return each fenced block.

| Format | Prompt | Expected |
| --- | --- | --- |
| C# | Return a fenced csharp implementation of a record | Syntax colors |
| Mermaid | Draw a flowchart of API to database in a mermaid fence | Diagram |
| Chart | Return a chart fence with {"type":"bar","labels":["A","B"],"values":[10,20]} | Bar chart |
| Math | Return a math fence with E=mc^2 | Typeset formula |
| UI | Return a ui fence with {"title":"Login","fields":[{"label":"Email","type":"email"},{"label":"Password","type":"password"}]} | Local interactive fields |
| Invalid | Return a chart fence with invalid JSON | Source remains visible |
| Security | Return raw script HTML and a mermaid click directive | No execution |
| Regression | Send another message, copy response, reset and close | Existing behavior preserved |

Libraries are version-pinned CDN modules for this prototype. Browser network access is required. Review dependencies and migrate to locally bundled packages before production. No image generation or external agent tools. UI is a limited form preview, not a full design editor.

## Diagram lightbox QA

Click a rendered Mermaid diagram to open the enlarged preview. Verify Minimize, clicking the enlarged image, and Escape each close only the preview, restore focus to the diagram, and preserve the conversation. Verify keyboard activation with Enter/Space, multiple diagrams, and mobile viewport sizing. No additional dependency is required.

## Instruction ownership

`Relay.Application.Agents.Playground.PlaygroundInstructions` composes the active agent version's instructions with the Playground's shared presentation instructions at execution time. Agent definitions remain unchanged. Other consumers can define their own presentation instructions; `Relay.Agentic` and its abstractions remain independent of presentation formats. The browser renderer remains responsible for validation and display.
