# Iteration 13 – Adaptive Decision Layer V1

## 1. Objective

The objective of this iteration was to implement the first adaptive decision layer for the XR AI Learning Companion.

Before this iteration, the three educational interaction styles—Supportive, Directive, and Socratic—were implemented and could be selected manually. Manual mode was useful for developing, testing, and comparing the individual interaction styles, but it did not provide adaptive behaviour.

The purpose of Adaptive Mode is to allow the system to select one appropriate interaction style for each learner turn based primarily on the learner's current message, while using recent conversation context when needed to interpret the learner's current interaction need.

The initial adaptive design therefore introduced a decision layer between the learner conversation and the interaction-style prompts:

Learner Message + Recent Session Context  
→ Adaptive Decision Layer  
→ Supportive / Directive / Socratic  
→ Selected Interaction-Style Prompt  
→ LLM Response

Only one interaction style is selected for each response. Hybrid or combined interaction styles are not used in this version.

This iteration also preserves participant and session isolation. The adaptive selector receives only the conversation context belonging to the currently active participant and current chat session. Previous sessions or conversations from other participants are not used for the adaptive decision.
## 2. Design Decision: Why an Adaptive Decision Layer Was Added

The three interaction styles had already been implemented as separate behavioural prompts. However, having three prompts alone does not make the AI Learning Companion adaptive. A mechanism was required to decide which interaction style should be used for the learner's current interaction.

The Adaptive Decision Layer was therefore introduced to make this selection dynamically.

The initial design follows four principles:

1. **One style per learner turn**  
   Each AI response uses one primary interaction style: Supportive, Directive, or Socratic. Hybrid styles are not used so that the behavioural differences between the three styles remain observable and can later be evaluated separately.

2. **Current learner need is the basis for adaptation**  
   The selected style should respond to the learner's current interaction need rather than remain fixed throughout the conversation. This allows the style to change from one turn to another.

3. **Recent context can support interpretation**  
   The learner's latest message is the main source for the decision. Recent messages from the same active session can provide additional context when the latest message is difficult to interpret on its own.

4. **Participant and session isolation**  
   Adaptive decisions must only use messages from the currently active participant and current chat session. Conversation data from another participant or a previous session must not influence the decision.

This separation also keeps the adaptive decision process independent from the three interaction-style prompts. The selector decides which style is appropriate, while the selected style prompt controls how the final educational response is produced.
## 3. Initial Adaptive Style Selection Rules

Adaptive Decision Layer V1 was designed to select one of the three interaction styles according to the learner's current interaction need.

### Supportive

Supportive was selected when the learner showed emotional or learning-difficulty cues such as:

- frustration,
- discouragement,
- anxiety or lack of confidence,
- feeling overwhelmed,
- repeated difficulty or confusion where reassurance and patient support appeared appropriate.

Example:

> "I'm really confused and frustrated. I don't think I can understand machine learning."

Expected selection: **Supportive**

### Directive

Directive was selected when the learner primarily requested clear information or explicit guidance, including:

- a definition,
- a normal explanation,
- instructions or a procedure,
- step-by-step guidance,
- what to do next,
- direct guidance when stuck.

Example:

> "What is machine learning?"

Expected selection: **Directive**

### Socratic

Socratic was intended for situations where the learner appeared ready to reason, reflect, or develop an emerging understanding, including:

- exploring why something happens,
- reasoning through a concept,
- making an inference or hypothesis,
- comparing ideas,
- reflecting on an explanation,
- showing partial understanding that could be developed through a focused question.

Example:

> "So does the computer learn by looking at examples?"

Expected selection: **Socratic**

### Ambiguous Messages and Fallback

The learner's latest message was intended to be the primary source for the adaptive decision. Recent conversation context could be used when the latest message was ambiguous.

If there was no previous conversation history, the selector used the current learner message alone.

If multiple cues were present, the selector was instructed to select the style that best addressed the learner's current primary learning need.

If the message remained genuinely ambiguous after considering the available recent context, **Directive** was used as the fallback style.

The Directive fallback was a researcher design decision for Adaptive Decision Layer V1 rather than a requirement taken directly from the interaction-style literature.
## 4. Technical Implementation of the Adaptive Selector

The adaptive decision logic was implemented in a separate backend module:

`adaptive/adaptiveStyleSelector.js`

Keeping the selector separate from `server.js` was a technical design decision. It separates adaptive decision logic from request handling, database operations, and final response generation, making the adaptive behaviour easier to inspect, modify, test, and document.

### LLM-Based Style Selection

The first adaptive implementation uses an LLM-based selector rather than only fixed keyword matching.

This was chosen because learner messages can contain overlapping or context-dependent cues. For example, a message may express confusion while also asking a reasoning question. Simple keyword matching could classify such messages only because a particular word such as "confused" appeared, without considering the learner's broader interaction need.

The selector therefore receives the learner conversation and asks the LLM to return exactly one label:

- `supportive`
- `directive`
- `socratic`

The selected label is then mapped to the corresponding interaction-style prompt before the final learner response is generated.

### Recent Conversation Context

The initial implementation provides the selector with up to the six most recent messages from the current session:

`messages.slice(-6)`

This does not represent six participants or six separate conversations. It represents a maximum of six recent user/assistant messages from the currently active chat.

Using six recent messages was an initial researcher and technical design choice. It was intended to provide enough local conversational context to interpret follow-up messages without supplying unnecessary earlier conversation history. This value was not derived directly from the reviewed literature and may be refined based on prototype testing.

### No-History Case

Conversation history is not required for an adaptive decision.

For the first learner message in a new session, the selector receives only the available current message and makes the style decision from that message.

For example:

`What is machine learning?`

can be classified without requiring any previous conversation.

### Two LLM Calls in Adaptive Mode

Adaptive Mode currently uses two LLM calls for each learner turn:

1. The first call performs interaction-style selection.
2. The second call generates the educational response using the Base Prompt together with the selected interaction-style prompt.

The flow is therefore:

Learner message + recent current-session context  
→ LLM-based adaptive selector  
→ selected style  
→ Base Prompt + selected style prompt  
→ final LLM response

Manual Mode does not require the adaptive selection call because the interaction style is selected directly by the user.

This architecture prioritizes a clear and inspectable separation between deciding **which interaction style to use** and controlling **how the selected style responds**.
## 5. Participant and Session Isolation

Adaptive behaviour must remain isolated between research participants and between separate chat sessions.

Each research session is identified using:

- a participant ID, and
- a unique internal chat ID.

When a participant starts a new session, `SessionManager` generates a new unique chat ID and initializes a clean conversation in `LLMManager`.

The active conversation context is maintained in Unity through `contextMessages`. This list contains only the user and assistant messages accumulated during the currently active session.

When a new session starts, the previous in-memory conversation context is cleared. When a session ends, the participant ID, chat ID, visible conversation, and local conversation context are also cleared.

The adaptive selector does not retrieve previous participant conversations from the SQLite database. It receives only the `messages` supplied with the current `/ask` request.

Therefore, the intended isolation flow is:

Participant P001  
→ Unique Chat A  
→ P001 current-session context  
→ Adaptive decision  
→ Response

End Session  
→ Local context cleared

Participant P002  
→ Unique Chat B  
→ Fresh P002 context  
→ Adaptive decision  
→ Response

This separation is important because a learner's adaptive interaction style should be determined from that learner's current session rather than from the behaviour or difficulties of another participant.

The SQLite database continues to preserve completed conversation records for research logging. Clearing the active Unity session does not delete previously stored database messages.

Participant/session isolation should also be explicitly validated during later end-to-end testing by ending one participant session, starting another participant session, and verifying that the new participant's first adaptive response is not influenced by the previous participant's conversation.
## 6. Initial Prototype Testing

After the initial Adaptive Decision Layer V1 was connected to the backend, controlled prototype tests were performed using one continuous learner session.

The purpose was to verify whether the selector could choose different interaction styles as the learner's interaction need changed during the conversation.

### Test 1 – Definition / Normal Explanation

Learner message:

> "What is machine learning?"

Expected style: **Directive**

Observed backend selection:

`Active style: directive`

Result: **Passed**

The learner requested a normal explanation of a concept. The selector correctly identified this as a need for clear information and selected the Directive interaction style.

### Test 2 – Frustration and Difficulty

The conversation continued in the same session.

Learner message:

> "I'm really confused and frustrated. I don't think I can understand machine learning."

Expected style: **Supportive**

Observed backend selection:

`Active style: supportive`

Result: **Passed**

The learner explicitly expressed confusion and frustration. The selector changed from Directive to Supportive within the same session, demonstrating that the adaptive style was not permanently fixed by the previous turn.

### Test 3 – Simple Emerging Understanding

The conversation then continued with:

> "So does the computer learn by looking at examples?"

Expected style: **Socratic**

Observed backend selection:

`Active style: supportive`

Result: **Did not match the expected adaptive behaviour**

The third message was intentionally written as a simple and natural learner response rather than as a highly developed or academically sophisticated reflection. The learner was beginning to check an emerging understanding of the concept, creating an opportunity for the Socratic style to develop that understanding through a focused question.

However, the selector continued to choose Supportive.

The sequence observed during the initial test was therefore:

`Directive → Supportive → Supportive`

rather than the intended:

`Directive → Supportive → Socratic`

This result identified a limitation in the initial adaptive decision behaviour and motivated the first refinement of the Adaptive Decision Layer.
## 7. Prototype Observation 1 – Previous-Cue Carry-Over

### Observed Problem

The third adaptive test revealed a problem in how recent conversation context influenced the style-selection decision.

Immediately before the third test, the learner had said:

> "I'm really confused and frustrated. I don't think I can understand machine learning."

This correctly resulted in:

`Active style: supportive`

The learner then continued with:

> "So does the computer learn by looking at examples?"

The second message no longer explicitly expressed frustration, discouragement, anxiety, or lack of confidence. Instead, the learner was checking a simple emerging understanding of the concept.

According to the Adaptive Decision Layer V1 rules, this created an opportunity for Socratic interaction because the learner's partial understanding could be developed through a focused question.

However, the selector returned:

`Active style: supportive`

### Interpretation

The observed behaviour suggested that the previous emotional cue was influencing the next adaptive decision too strongly.

Although the initial selector instructions stated that the latest learner message should receive primary importance, the selector also received up to six recent conversation messages. In this test, the previous frustration message and the Supportive response remained part of that recent context.

The result indicated that the initial instruction was not sufficiently explicit about when previous emotional cues should stop influencing a new style decision.

### Why This Required Refinement

Adaptive Mode is intended to respond to the learner's current interaction need and allow the interaction style to change from turn to turn.

If a previous frustration cue causes Supportive behaviour to continue after the learner has moved into a different type of interaction, the system may become unnecessarily persistent in one style.

The issue was therefore identified as a **previous-cue carry-over problem**.

The next refinement should preserve the usefulness of recent conversational context while making the following principle more explicit:

> The latest learner message is the primary evidence for style selection. Previous emotional or difficulty cues should not by themselves cause the same style to continue when those cues are no longer present in the learner's current message.

This observation and the resulting refinement are based on prototype testing and researcher analysis. They are not presented as a direct requirement from the reviewed literature.
## 8. Adaptive Refinement 1 – Prioritizing the Current Learner Message

### Reason for the Refinement

Prototype Observation 1 showed that a previous emotional cue could continue to influence the next adaptive decision even when the learner's current message no longer expressed that emotional need.

The initial test produced:

`Directive → Supportive → Supportive`

The third learner message was:

> "So does the computer learn by looking at examples?"

Although this message did not contain the frustration expressed in the previous turn, the selector continued to choose Supportive.

### Refinement Made

The `CONTEXT RULES` in `adaptiveStyleSelector.js` were refined.

The original instructions already stated that the latest learner message should receive primary importance. However, this was not sufficiently explicit about how previous cues should be treated.

The refined instructions made the following behaviour explicit:

- The latest learner message must be treated as the primary evidence for every style-selection decision.
- The selector should first determine the learner's current interaction need from the latest message itself.
- Earlier messages should only be used when necessary to understand the meaning or reference of the latest message.
- Previous emotional or difficulty cues must not by themselves cause Supportive to continue when those cues are no longer expressed or clearly relevant.
- A previous interaction style must not continue simply because it was selected in the preceding turn.
- If the latest learner message presents a new interaction need, the selector should select the style that best matches that new need.

No changes were made to the Supportive, Directive, or Socratic response prompts during this refinement. The change was limited to the adaptive style-selection instructions.

### Rationale

The purpose of this refinement was not to remove conversation context.

Recent context remains useful for understanding ambiguous follow-up messages. However, Adaptive Mode is intended to respond to the learner's current interaction need. Therefore, previous learner states should provide context without unnecessarily determining later style selections.

This was a researcher-designed refinement based on observed prototype behaviour.

### Retest After Refinement

A fresh participant session was started and the same sequence was tested again.

#### Retest 1

Learner:

> "What is machine learning?"

Expected: **Directive**

Observed:

`Active style: directive`

Result: **Passed**

This test also demonstrated that the first adaptive decision could be made with no previous conversation history.

#### Retest 2

Learner:

> "I'm really confused and frustrated. I don't think I can understand machine learning."

Expected: **Supportive**

Observed:

`Active style: supportive`

Result: **Passed**

#### Retest 3

Learner:

> "So does the computer learn by looking at examples?"

Expected: **Socratic**

Observed:

`Active style: directive`

Result: **Did not match the expected Socratic behaviour**

### Outcome of Refinement 1

The result changed from:

`Directive → Supportive → Supportive`

to:

`Directive → Supportive → Directive`

This indicates that the previous emotional cue no longer caused Supportive to persist into the third turn.

Therefore, Refinement 1 addressed the previously observed Supportive carry-over problem.

However, the third test exposed a separate limitation: the selector interpreted the learner's simple understanding-check question as a request for direct information rather than as an opportunity to develop emerging understanding through Socratic questioning.

This led to a second prototype observation requiring further refinement.

## 9. Prototype Observation 2 – Natural Emerging Understanding Was Classified as Directive

The learner message:

> "So does the computer learn by looking at examples?"

was intentionally phrased as a simple and natural learner question.

The learner was not expected to produce a highly developed reflection or sophisticated conceptual explanation. Instead, the message represented an early attempt to connect the previous explanation with a basic understanding of the concept.

The Adaptive Decision Layer selected:

`Active style: directive`

The result suggests that the initial Socratic selection criteria were too narrow for this type of natural learner interaction.

The selector could interpret a question such as "So does...?" primarily as a request for confirmation or information and therefore classify it as Directive. However, within the intended interaction design, simple expressions such as:

- "So does that mean...?"
- "Is it like...?"
- "So it learns from examples?"
- "I think it works like this..."

can also represent emerging learner understanding.

When the learner is attempting to formulate, test, or develop their own understanding, the Socratic style may be appropriate because it can respond with a focused question that encourages the learner to continue reasoning.

The next refinement should therefore make the distinction between **direct information seeking** and **emerging learner reasoning** more explicit without making every ordinary question Socratic.

This observation is based on prototype testing and researcher analysis rather than being presented as a direct requirement from the reviewed literature.
## 10. Adaptive Refinement 2 – Recognizing Emerging Learner Understanding

### Reason for the Refinement

Refinement 1 prevented the previous emotional cue from unnecessarily keeping the interaction in Supportive mode. However, the retest revealed a second limitation.

The learner message:

> "So does the computer learn by looking at examples?"

was classified as:

`Active style: directive`

The learner was not simply requesting new information. The message represented an attempt to check and develop an understanding based on the previous explanation.

Within the intended interaction design, this type of emerging understanding should provide an opportunity for Socratic interaction.

Therefore, a second refinement was required to make the distinction between direct information seeking and emerging learner reasoning more explicit.

### Refinement Made

The `SOCRATIC` selection criteria in `adaptiveStyleSelector.js` were refined.

The selector was instructed to select Socratic when the learner is actively forming, testing, or developing their own understanding.

Additional examples of this type of learner interaction were added:

- "So does that mean...?"
- "Is it like...?"
- "So it learns from examples?"
- "I think it works like this..."

A further distinction was added between ordinary information seeking and emerging understanding:

- If the learner mainly asks for new information, a definition, an explanation, instructions, or a direct answer, Directive should be selected.
- If the learner expresses or tests their own developing interpretation of information already discussed, Socratic should be selected.
- A message should not be classified as Socratic merely because it is written as a question.

These examples are classification examples for the Adaptive Decision Layer. They are not hard-coded learner tasks or hard-coded system responses.

### Rationale

The purpose of this refinement was to allow the adaptive system to recognize simple and natural expressions of partial understanding.

A learner does not need to use sophisticated reflective language to demonstrate emerging reasoning. Short questions such as "So does that mean...?" can indicate that the learner is attempting to connect new information with their developing understanding.

At the same time, the refinement preserves the distinction between a learner requesting information and a learner actively testing an interpretation.

This was a researcher-designed refinement based on the observed prototype behaviour.

### Retest After Refinement 2

The same three-turn scenario was tested again in Adaptive Mode.

#### Retest 1

Learner:

> "What is machine learning?"

Expected: **Directive**

Observed:

`Active style: directive`

Result: **Passed**

The learner requested new information and a direct explanation, which matched the Directive selection criteria.

#### Retest 2

Learner:

> "I'm really confused and frustrated. I don't think I can understand machine learning."

Expected: **Supportive**

Observed:

`Active style: supportive`

Result: **Passed**

The learner explicitly expressed confusion and frustration, which matched the Supportive selection criteria.

#### Retest 3

Learner:

> "So does the computer learn by looking at examples?"

Expected: **Socratic**

Observed:

`Active style: socratic`

Result: **Passed**

The selector recognized the message as an attempt to test an emerging understanding rather than only as a request for direct information.

### Comparison Across Adaptive Iterations

The same learner dialogue produced the following style-selection sequences:

**Initial Adaptive V1**

`Directive → Supportive → Supportive`

The previous emotional cue continued to influence the third turn.

**After Refinement 1**

`Directive → Supportive → Directive`

The Supportive carry-over did not persist in this retest, but the learner's emerging understanding was still interpreted as direct information seeking.

**After Refinement 2**

`Directive → Supportive → Socratic`

All three turns matched the intended style-selection behaviour for this test scenario.

### Outcome

Refinement 2 addressed the specific classification problem identified in Prototype Observation 2 for the tested dialogue.

The result demonstrates that the Adaptive Decision Layer can change interaction style across consecutive turns according to different learner cues within the same session.

However, this test does not establish that the selector will classify every possible learner message correctly. Additional validation with varied and ambiguous learner messages is still required before the adaptive selection behaviour can be considered sufficiently tested.

