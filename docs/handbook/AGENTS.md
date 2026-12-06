# Handbook authoring instructions

These instructions apply to all files under docs/handbook and supplement the repository root AGENTS.md.

## Audience and purpose

Write an English professional reference for engineers, architects, technical leads and GH-600 certification candidates. Teach how to design, implement, verify and govern agentic systems using C#, .NET, Microsoft Agent Framework and Microsoft.Extensions.AI. Relay is the recurring practical business case, not the only applicable architecture.

## Chapter structure

- Explain the business problem and why the concept matters.
- Provide the English term and precise definition, then explain internals, responsibilities, boundaries and execution flow.
- Include diagrams, comparison tables, relevant C# or protocol examples, alternatives and trade-offs where useful.
- Cover security, reliability, failure modes and verification as appropriate.
- Use realistic scenario-based architecture reviews with constraints, competing approaches, a recommended decision, reasoning and verification evidence. Prefer applied judgment over direct definition questions. Use original exam-style scenarios; never claim they are actual exam questions.
- Distinguish implemented and verified behavior from illustrative code, hypothetical scenarios and proposed architecture. Formal assessments remain separate; record scores in outline.md.

## GitHub Markdown formatting

Use native GitHub alerts, with a meaningful heading and concise explanation:

> [!CAUTION]
> **Critical risk:** Security violations, unauthorized actions, irreversible effects or unsafe assumptions.

> [!WARNING]
> **Operational risk:** Reliability hazards, failure modes, compatibility issues or production pitfalls.

> [!IMPORTANT]
> **Key principle:** Essential architecture rules and exam distinctions.

> [!NOTE]
> **Clarification:** Technical context, version details or limitations.

> [!TIP]
> **Best practice:** Practical engineering recommendations.

Use CAUTION for danger cards; do not rely on custom HTML/CSS for colored boxes. Do not overuse alerts or use color alone to communicate meaning. Use consistent heading levels, fenced code with language identifiers, blank lines between logical code blocks, descriptive links and accessible SVG diagrams. Keep assets inside the corresponding zero-padded day folder.

## Progress and verification

Update outline.md after every completed lesson, practical lab, assessment or verified milestone. Track theory, implementation, verification and assessment independently. Do not mark planned content complete. Verify relative links, table of contents anchors and diagrams when possible; report unverified results. Consult official versioned documentation for technical claims and exam objectives. Keep credentials out of examples and repository files. Do not merge before successful CI and explicit owner authorization.
