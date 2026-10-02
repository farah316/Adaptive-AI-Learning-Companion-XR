# Iteration 12 – Dynamic Manual Style Selection

## Objective

The objective of this iteration was to implement and verify dynamic pedagogical style selection in Manual Mode.

Previously, the Supportive, Directive, and Socratic interaction styles had been developed and tested individually. However, switching between them required development-level changes rather than direct selection through the XR interface.

This iteration connected the Unity interaction controls with the backend so that the user can select a pedagogical style without modifying the code.

The main goals were to:

- allow the user to select Supportive, Directive, or Socratic behaviour through the XR interface;
- send the selected interaction mode and style from Unity to the backend;
- dynamically activate the corresponding pedagogical prompt in the backend;
- keep the selected style active for subsequent interactions until the user changes it;
- verify that each selection produces the intended and observably different pedagogical behaviour.

This implementation provides a controlled mechanism for testing the three interaction styles and prepares the prototype for later cross-style validation.
## Unity-Side Mode and Style Selection

Two dropdown controls were connected to `LLMManager.cs`:

- `modeDropdown` controls whether the interaction is Adaptive or Manual.
- `styleDropdown` controls the pedagogical style when Manual Mode is selected.

The current dropdown mapping is:

### Interaction Mode

- Value `0` → Adaptive
- Value `1` → Manual

### Manual Interaction Style

- Value `0` → Supportive
- Value `1` → Directive
- Value `2` → Socratic

Before sending a request to the backend, Unity converts the dropdown values into string values used by the backend.

When Manual Mode is active, the selected style is mapped to `supportive`, `directive`, or `socratic`. When Adaptive Mode is selected, `selectedStyle` remains empty because style selection is intended to be handled later by the Adaptive Decision Layer.

Both values are included in the conversation request together with the participant ID, chat ID, and conversation messages:

Interaction Mode
+
Selected Style
+
Conversation Context
↓
Backend Request

This approach keeps the XR interface selection synchronized with the backend without requiring code changes whenever a different Manual interaction style is tested.
## Backend Dynamic Style Selection

The backend receives both `interactionMode` and `selectedStyle` from the Unity client.

When the received interaction mode is `manual`, the backend checks the selected style and assigns the corresponding pedagogical prompt:

- `supportive` → Supportive prompt
- `directive` → Directive prompt
- `socratic` → Socratic prompt

The backend stores two related values during this process:

- `activeStylePrompt` contains the prompt instructions for the selected pedagogical style.
- `activeStyle` contains the name of the style currently being used.

The selected style prompt is then combined with the shared Base Prompt before the conversation is sent to the LLM.

The resulting flow is:

Unity Manual Selection
→ `selectedStyle`
→ Backend Style Selection
→ Base Prompt + Selected Style Prompt
→ LLM
→ Pedagogically Styled Response

This implementation allows the same backend endpoint and LLM integration to support all three Manual interaction styles dynamically. A different backend route or separate LLM implementation is therefore not required for each pedagogical style.

If an invalid style value is received while Manual Mode is active, the backend returns an error instead of silently selecting a different pedagogical style.
## Manual Mode Validation

The dynamic Manual Mode implementation was tested by selecting each of the three pedagogical interaction styles through the Unity interface and sending learner messages to the backend.

The validation confirmed that:

- selecting Supportive resulted in the backend activating the Supportive prompt;
- selecting Directive resulted in the backend activating the Directive prompt;
- selecting Socratic resulted in the backend activating the Socratic prompt;
- the selected style could be changed through the dropdown without modifying the Unity or backend code;
- the backend logs correctly displayed the received interaction mode, selected style, and active style;
- conversation context continued to be maintained when the interaction style was changed during the same chat.

The generated responses also reflected the intended differences between the three styles: Supportive responses emphasized appropriate encouragement and learning support, Directive responses emphasized structure and active guidance, and Socratic responses emphasized learner reasoning through focused questions.

This validation confirmed that Manual Mode can dynamically switch between the three previously developed pedagogical interaction styles.
## Design Rationale

Dynamic Manual style selection was implemented before the Adaptive Decision Layer to provide a controlled way to activate and test each pedagogical interaction style independently.

This decision has several purposes:

- it removes the need to modify backend code when switching between Supportive, Directive, and Socratic styles;
- it allows each style to be tested independently under the same XR and LLM setup;
- it provides a controlled basis for later cross-style validation using the same learner scenarios;
- it separates problems in individual style behaviour from problems that may later occur in adaptive style selection;
- it keeps the three pedagogical style components reusable for both Manual and future Adaptive interaction modes.

This is primarily a research and technical design decision rather than a direct requirement from the reviewed literature. The literature informed the pedagogical behaviour of the individual styles, while the Manual selection mechanism was introduced as part of the prototype architecture and evaluation workflow.
## Limitations and Current Status

At the end of this iteration, dynamic style selection is functional only in Manual Mode.

The current limitations are:

- Adaptive Mode is visible in the XR interface but the Adaptive Decision Layer has not yet been implemented.
- When Adaptive Mode is selected, Unity sends an empty `selectedStyle` because the backend is expected to determine the appropriate style in a later iteration.
- The backend currently contains the completed Manual Mode selection logic but does not yet contain functional Adaptive style-selection logic.
- The currently active style is not yet returned to Unity as part of the backend response.
- Therefore, Adaptive Mode does not yet display a read-only `Active Style` indicator in the XR interface.
- Participant ID (`P001`) and chat ID (`chat-001`) are still temporary fixed identifiers.
- A clean New Chat/reset mechanism is not yet available for controlled cross-style comparison.

The current functional state is:

Manual Mode
→ User selects style
→ Unity sends selected style
→ Backend activates corresponding prompt
→ LLM generates response using that style

The next technical requirement is to implement the Adaptive Decision Layer so that the system can select among Supportive, Directive, and Socratic interaction styles based on learner cues, interaction needs, and relevant conversational context.
## Related Code Snapshots

The implementation documented in this iteration is preserved in the following code snapshots:

- `code-snapshots/unity-csharp/code-06-manual-mode-and-style-selection.cs`
  - Unity-side dropdown mapping for Manual and Adaptive modes.
  - Maps the Manual style selection to Supportive, Directive, or Socratic.
  - Sends `interactionMode` and `selectedStyle` to the backend.

- `code-snapshots/backend-javascript/code-07-manual-style-selection.js`
  - Backend-side Manual Mode style-selection logic.
  - Dynamically activates the Supportive, Directive, or Socratic interaction style according to the value received from Unity.

These snapshots represent the functional Manual Mode implementation used during this iteration. Adaptive style selection is intentionally excluded because the Adaptive Decision Layer had not yet been implemented.
