# Iteration 11 – Manual and Adaptive Interaction Architecture

## Objective

The objective of this iteration was to define an interaction architecture that supports both manual and adaptive use of the three pedagogical interaction styles: Supportive, Directive, and Socratic.

The three interaction styles had already been developed and validated individually. However, a mechanism was needed to determine how these styles would be selected during actual learner interaction.

Two interaction modes were therefore defined:

- **Manual Mode:** the user explicitly selects one of the three interaction styles.
- **Adaptive Mode:** the system selects the interaction style dynamically according to the learner's current interaction needs and conversational context.

This architecture separates direct user-controlled style selection from system-driven adaptation while allowing both modes to use the same underlying pedagogical interaction styles.
## Design Decision: Why Two Interaction Modes Were Introduced

The prototype includes three pedagogical interaction styles, but style selection can serve two different purposes in the system.

Manual Mode was introduced to provide explicit control over the interaction style. This allows a specific style to remain active until it is changed by the user. It is useful for development, debugging, isolated style testing, and later cross-style comparison because the same learner scenario can be tested intentionally with Supportive, Directive, and Socratic behaviour.

Adaptive Mode was defined for the adaptive component of the AI Learning Companion. In this mode, the learner does not manually select a pedagogical style. Instead, the system is intended to determine an appropriate interaction style dynamically from learner cues and interaction needs derived from the current message and relevant conversational context.

The two modes therefore have different roles:

- **Manual Mode:** provides controlled and explicit style selection.
- **Adaptive Mode:** provides system-driven style selection based on the learner interaction.

Keeping both modes allows the individual pedagogical styles to be tested under controlled conditions while also providing an architecture for evaluating adaptive style selection.

At this stage, Manual Mode has been implemented and tested. Adaptive Mode is part of the defined architecture, but the Adaptive Decision Layer has not yet been implemented.
## Interaction Mode Architecture

The interaction architecture separates the selection process into two levels.

### Manual Mode

In Manual Mode, the user selects the pedagogical interaction style directly:

Manual
→ Supportive
→ Directive
→ Socratic

The selected style remains active until the user chooses a different style.

This provides a controlled way to test each pedagogical behaviour independently and later compare how the same learner input is handled by different styles.

### Adaptive Mode

In Adaptive Mode, the learner does not select a pedagogical style directly.

The intended architecture is:

Learner Message
→ Adaptive Decision Layer
→ Learner Cues and Interaction Needs
→ Supportive / Directive / Socratic
→ LLM Response

The Adaptive Decision Layer is intended to consider the learner's current message together with relevant conversational context when available.

For example, the future decision mechanism may distinguish between situations where the learner needs emotional or educational support, explicit structured guidance, or an opportunity for reasoning and reflection.

The Adaptive Decision Layer is not yet implemented in this iteration. This section defines the architecture that will guide its later implementation.
## Manual Mode vs Adaptive Mode Responsibilities

Although both modes use the same three pedagogical interaction styles, they differ in who controls the style-selection decision.

| Aspect | Manual Mode | Adaptive Mode |
|---|---|---|
| Style selection | User-controlled | System-controlled |
| Available styles | Supportive, Directive, Socratic | Supportive, Directive, Socratic |
| Selection basis | Explicit user choice | Learner cues and interaction needs |
| Conversation context | Used by the selected pedagogical style | Intended to support both style selection and response generation |
| Style duration | Remains active until manually changed | Intended to change dynamically when learner needs change |
| Main purpose | Controlled interaction and style testing | Adaptive pedagogical interaction |

The important architectural distinction is that the pedagogical prompts themselves are reusable components. Manual and Adaptive modes do not require separate versions of Supportive, Directive, and Socratic behaviour.

Instead, the modes determine **how a style is selected before the corresponding pedagogical prompt is used to generate the response**.

This separation keeps style behaviour and style-selection logic conceptually distinct. It also allows the three pedagogical styles to be developed and validated independently from the later Adaptive Decision Layer.
## Design Rationale: Separation of Mode and Style

Interaction mode and interaction style were intentionally treated as two separate concepts in the prototype architecture.

The interaction mode determines how the pedagogical style is selected:

- Manual Mode → the user selects the style.
- Adaptive Mode → the system selects the style.

The interaction style determines how the AI Learning Companion behaves after that selection:

- Supportive → emphasizes appropriate encouragement, reassurance, and constructive learning support.
- Directive → emphasizes clear structure, active guidance, and logical progression.
- Socratic → emphasizes learner reasoning through focused questions and progressive scaffolding.

This separation was chosen because adaptation should not require separate versions of the pedagogical behaviours. The same Supportive, Directive, and Socratic style components can be reused regardless of whether the style was selected manually or by the future Adaptive Decision Layer.

The architecture therefore separates two responsibilities:

Interaction Mode
→ decides how a style is selected

Interaction Style
→ determines how the AI responds

This modular separation also makes the prototype easier to test and refine because style-selection logic can be changed without redesigning the individual pedagogical interaction styles.
## Current Implementation Status

The two-mode architecture has been defined, but the implementation is currently at different stages for the two modes.

### Manual Mode

Manual Mode has been implemented in the prototype.

The current implementation allows the user to:

- select Manual as the interaction mode;
- choose Supportive, Directive, or Socratic as the interaction style;
- send the selected mode and style from Unity to the backend;
- dynamically activate the corresponding pedagogical prompt in the backend;
- continue the conversation using the selected style;
- change the selected style without modifying the backend code.

The Manual Mode implementation has also been tested with all three interaction styles.

### Adaptive Mode

Adaptive Mode is currently represented in the user interface and overall architecture, but the Adaptive Decision Layer has not yet been implemented.

Therefore, Adaptive Mode should not yet be treated as a functional adaptive interaction mode.

The next development stage will implement the decision mechanism responsible for selecting Supportive, Directive, or Socratic behaviour dynamically from learner cues, interaction needs, and relevant conversational context.
## Limitations and Next Development Requirement

The architecture currently defines both Manual and Adaptive interaction modes, but only Manual Mode has complete style-selection behaviour.

The main current limitation is that Adaptive Mode does not yet contain a decision mechanism for selecting an interaction style. Therefore, the system cannot yet analyze a learner interaction and independently decide whether Supportive, Directive, or Socratic behaviour should be used.

The Adaptive Decision Layer will need to define:

- how learner cues and interaction needs are identified;
- how the current learner message is considered when no previous conversation history exists;
- how recent conversational context contributes to later decisions;
- how ambiguous or conflicting cues are handled;
- how the system maps the identified interaction need to Supportive, Directive, or Socratic behaviour;
- how the selected style is communicated back to the XR interface for transparency and later analysis.

These decisions will be implemented and documented in a later development iteration rather than being treated as completed functionality in the current architecture.
## Related Code Snapshots

The implementation associated with the currently functional Manual Mode is preserved in the following code snapshots:

- `code-snapshots/unity-csharp/code-06-manual-mode-and-style-selection.cs`
  - Unity-side interaction mode and manual style selection.
  - Sends `interactionMode` and `selectedStyle` to the backend.

- `code-snapshots/backend-javascript/code-07-manual-style-selection.js`
  - Backend-side Manual Mode style selection.
  - Dynamically selects the Supportive, Directive, or Socratic prompt according to the style received from Unity.

The Adaptive Decision Layer is not included in these snapshots because it has not yet been implemented.
