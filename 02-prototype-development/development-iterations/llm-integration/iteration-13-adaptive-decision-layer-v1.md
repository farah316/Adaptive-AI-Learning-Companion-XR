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
## 8. Refinement 1 – Reducing Previous-Cue Carry-Over

### Reason for the Refinement

The initial adaptive test revealed that a previous emotional cue could influence the style selection even after the learner's current need had changed.

The initial test sequence was:

1. "What is machine learning?" → Directive
2. "I'm really confused and frustrated. I don't think I can understand machine learning." → Supportive
3. "So does the computer learn by looking at examples?" → Supportive

The third learner message no longer expressed frustration. Instead, it showed emerging understanding of the concept. Under the intended adaptive design, this was considered an opportunity for Socratic interaction.

However, the selector remained Supportive. This suggested that the previous frustration cue was influencing the new decision too strongly.

### Refinement

The context-selection rules in `adaptiveStyleSelector.js` were refined so that the latest learner message became the primary evidence for every style-selection decision.

The refined rules explicitly stated that:

- the latest learner message should be evaluated first;
- earlier messages should only be used when necessary to interpret the current message;
- previous emotional or difficulty cues should not automatically cause Supportive interaction to continue;
- a previous interaction style should not continue simply because it was selected earlier;
- if the latest message shows a new interaction need, the selector should choose the style that best matches that new need.

No changes were made to the Supportive, Directive, or Socratic response prompts during this refinement. The change was limited to the adaptive style-selection context rules.

### Retest

The same interaction pattern was tested again using a fresh participant/session.

Results:

1. "What is machine learning?" → Directive ✓
2. "I'm really confused and frustrated. I don't think I can understand machine learning." → Supportive ✓
3. "So does the computer learn by looking at examples?" → Directive ✗ (Expected: Socratic)

Before Refinement 1:

**Directive → Supportive → Supportive**

After Refinement 1:

**Directive → Supportive → Directive**

### Interpretation

In this retest, the previous emotional cue no longer caused the selector to remain in Supportive mode. Therefore, the refinement appeared to address the specific previous-cue carry-over problem observed in the initial prototype test.

However, the third turn was still not classified as Socratic. Instead, it was classified as Directive.

This indicated a separate limitation: the selector was no longer carrying the previous Supportive state forward, but it was not yet recognising simple expressions of emerging understanding as opportunities for Socratic interaction.

This result therefore motivated a second refinement focused specifically on Socratic classification.
## 9. Prototype Observation 2 and Refinement 2 – Recognising Simple Emerging Understanding

### Observation

After Refinement 1, the previous Supportive cue no longer persisted into the next turn. However, a new classification limitation became visible.

The learner message:

> "So does the computer learn by looking at examples?"

was classified as:

**Directive**

The expected style under the intended adaptive design was:

**Socratic**

The learner was not asking for a new definition, procedure, or step-by-step explanation. Instead, the learner was checking an emerging understanding of the concept in simple and natural language.

This type of learner utterance is important because learners may express partial understanding through short confirmation statements or questions rather than through explicit reasoning language.

Examples include:

- "So does that mean...?"
- "Is it like...?"
- "So it learns from examples?"
- "I think it works like this..."

### Interpretation

The initial Socratic selection rules included cues such as reasoning, reflection, inference, hypothesis, comparison, and partial understanding.

However, the prototype test indicated that these rules were too narrow for some natural learner expressions. A simple confirmation question could still be interpreted as a request for direct information and therefore classified as Directive.

This was treated as a prototype observation rather than a literature-derived requirement.

### Refinement 2

The Socratic classification guidance in `adaptiveStyleSelector.js` was refined to explicitly recognise simple expressions of emerging or partial understanding.

The refinement clarified that Socratic interaction can be appropriate when the learner:

- proposes their own interpretation of a concept;
- checks whether their understanding is correct;
- reformulates an explanation in their own words;
- makes a simple prediction or inference;
- shows partial understanding that can be developed through a focused question.

The purpose of this refinement was not to classify every confirmation question as Socratic. Direct factual questions and requests for explanations should still be classified as Directive.

Instead, the refinement distinguished between:

**Requesting information → Directive**

and

**Expressing or checking an emerging understanding → Socratic**

### Rationale

This refinement was introduced to make the adaptive selector respond to realistic learner language rather than requiring learners to express sophisticated reasoning explicitly.

The change was a researcher design refinement based on prototype testing and observed system behaviour.
## 10. Refinement 2 Validation – Successful Recognition of Emerging Understanding

### Validation Test

After refining the Socratic classification guidance, the adaptive selector was tested again using natural learner dialogue.

The learner had previously received a Directive explanation about `for` and `while` loops and then stated:

> "I think a for loop is better when I already know how many times something should repeat. Am I thinking about it correctly?"

The learner was not requesting a new definition or a step-by-step explanation. Instead, the learner was expressing their own interpretation and checking whether that understanding was correct.

### Result

The adaptive selector classified the turn as:

**Socratic ✓**

The AI responded:

> "Yes, that's a useful rule of thumb. What kind of situation can you think of where you would not know in advance how many repetitions are needed?"

This response acknowledged the learner's current understanding without repeating the complete explanation. It then used a focused question to encourage the learner to reason about when a different type of loop might be appropriate.

### Turn-by-Turn Adaptive Behaviour

The same conversation also demonstrated changes in interaction style according to the learner's current need:

1. Learner expressed confusion and low confidence about loops → **Supportive**
2. Learner explicitly requested a step-by-step explanation → **Directive**
3. Learner requested a direct comparison between `for` and `while` loops → **Directive**
4. Learner expressed and checked their own emerging understanding → **Socratic**

Observed sequence:

**Supportive → Directive → Directive → Socratic**

### Interpretation

This test provided evidence that the refined selector could recognise a natural expression of emerging understanding and select Socratic interaction accordingly.

It also demonstrated that the adaptive system did not simply retain the previously selected interaction style. Within the same session, the selected style changed according to changes in the learner's current interaction need.

This validation supports the intended turn-by-turn adaptive behaviour of the prototype for this tested dialogue. It does not establish that all possible learner expressions will be classified correctly, so additional testing and refinement remain necessary.
## 11. Prototype Observation 3 – Socratic Follow-Up Misclassified as Supportive

### Observation

After the successful Socratic classification in the previous test, the AI asked the learner:

> "What kind of situation can you think of where you would not know in advance how many repetitions are needed?"

The learner then replied:

> "I'm not sure. I can't think of an example."

The adaptive selector classified this new turn as:

**Supportive**

However, under the intended interaction design, the expected style was:

**Socratic**

### Why This Was Considered a Misclassification

When considered in isolation, phrases such as "I'm not sure" can indicate uncertainty or difficulty and may reasonably suggest Supportive interaction.

However, in this case, the message was a direct response to a Socratic question. The learner was not expressing emotional distress, frustration, anxiety, or low confidence. Instead, the learner was unable to answer the reasoning question that had just been presented.

According to the intended Socratic interaction design, this situation should continue through the Socratic scaffolding process:

**Question → learner is stuck → small hint or scaffold → another focused question**

Instead, the selector interpreted the learner's uncertainty primarily as a difficulty cue and switched from Socratic to Supportive.

### Observed Consequence

After Supportive was selected, the AI provided a password example and a code example explaining the use of a `while` loop.

Although the response was educationally relevant, it moved away from the intended Socratic process by providing most of the explanation rather than first offering a small scaffold and returning the reasoning task to the learner.

The observed sequence became:

**Socratic → learner unable to answer → Supportive**

rather than the intended:

**Socratic → learner unable to answer → Socratic scaffold**

### Interpretation

This observation revealed an important contextual limitation in the adaptive selector.

The latest learner message should remain the primary evidence for style selection. However, short responses such as:

- "I'm not sure."
- "I don't know."
- "I can't think of an example."
- "Maybe, but I'm not sure."

can be difficult to interpret correctly without considering the immediately preceding interaction.

If such a response directly follows a Socratic reasoning question and does not contain clear emotional distress, it may represent difficulty answering the question rather than a need to switch to Supportive interaction.

Therefore, the next refinement should improve the selector's ability to distinguish between:

**Emotional or confidence-related difficulty → Supportive**

and

**Difficulty answering an active Socratic reasoning question → Socratic scaffold**

This observation was derived from prototype testing and represents a researcher design refinement opportunity rather than a literature-derived classification rule.
## 12. Prototype Observation 4 – Supportive Style Selected Correctly but Response Was Too Technical

### Test Context

During adaptive validation, the learner entered:

> "I'm confused about recursion. It feels too difficult for me."

The adaptive selector correctly classified the learner's current need as:

**Supportive ✓**

This indicated that the adaptive decision layer successfully recognised the learner's explicit confusion and difficulty.

### Observed Response Behaviour

Although the correct interaction style was selected, the generated Supportive response was more technically detailed than intended.

The response moved quickly from acknowledging the learner's difficulty into a relatively complete explanation of recursion, including concepts such as:

- the base case;
- the recursive case;
- multiple technical details;
- and a code example.

### Why This Was Considered a Problem

The intended Supportive interaction is not only defined by a friendly tone. When a learner explicitly indicates that a topic feels difficult or overwhelming, the interaction should also avoid increasing the learner's immediate information load.

For this type of learner message, the intended response progression was:

**Acknowledge difficulty → provide natural reassurance → offer one manageable learning step → continue gradually**

The observed response instead followed a pattern closer to:

**Acknowledge difficulty → provide a substantial technical explanation**

The educational information itself was relevant, but the amount and timing of the information did not sufficiently reflect the learner's expressed difficulty.

### Interpretation

This test showed that correct adaptive style selection does not automatically guarantee that the generated response will strongly follow the intended behaviour of that style.

The adaptive selector and the interaction-style prompt therefore need to be evaluated separately:

- **Style-selection result:** PASS
- **Supportive response-style adherence:** PARTIAL

This distinction became important for subsequent prototype refinement because the observed issue was not primarily a classification problem. The selector had already chosen Supportive correctly.

Instead, the Supportive response prompt required refinement so that explicit learner difficulty would lead to more gradual and manageable educational support.

This observation was derived from prototype testing and was treated as a prompt-design refinement opportunity.
## 13. Supportive Prompt Refinement and Validation

Following Prototype Observation 4, the Supportive interaction prompt was refined iteratively. The purpose was not to make every Supportive response short. The purpose was to provide more gradual support when the learner explicitly expressed confusion, frustration, discouragement, low confidence, or feeling overwhelmed.

### Refinement 1 – Limiting Immediate Technical Detail

The first refinement instructed the Supportive style to prioritise reassurance and one small, manageable explanation or next step when the learner explicitly indicated that the topic felt difficult.

It also discouraged immediately providing:

- a long technical explanation;
- several concepts at once;
- or a detailed code example.

The same learner message was then tested again:

> "I'm confused about recursion. It feels too difficult for me."

The adaptive selector again selected:

**Supportive ✓**

However, the response still developed into a relatively long explanation containing several recursion concepts and a code example.

**Result: PARTIAL**

The refinement influenced the response but did not sufficiently reduce the amount of information presented to the struggling learner.

### Refinement 2 – Progressive Supportive Scaffolding

The prompt was then refined to define a clearer progression for learners who explicitly expressed difficulty.

The intended progression became:

**Acknowledge → Reassure → One manageable learning step → Invite continuation → Gradually expand**

The prompt instructed the companion to provide additional detail as the learner asked for it or showed readiness, rather than presenting the complete explanation immediately.

### Refinement 3 – Consolidating Overlapping Instructions

During further refinement, several Supportive instructions had begun to describe similar behaviours in slightly different ways.

Rather than continuing to append additional rules, the relevant instructions were consolidated into a single progressive supportive scaffolding process.

For a learner expressing confusion, frustration, discouragement, low confidence, or feeling overwhelmed, the refined prompt instructed the companion to:

1. briefly acknowledge the learner's difficulty;
2. provide natural reassurance without exaggeration;
3. provide one simple explanation, example, or manageable next step;
4. invite the learner to continue with the next small step when appropriate;
5. provide additional technical detail gradually as the learner asks for it or shows readiness.

The prompt also explicitly stated that the first response to a struggling learner should reduce complexity rather than immediately present several concepts, detailed code, or a complete technical explanation.

### Retest Result

The same recursion message was tested again.

The response became shorter and simpler than the initial version. However, the companion still introduced a code example during the first response.

This was inconsistent with the intended progressive scaffolding behaviour for a learner who had explicitly stated that the topic felt too difficult.

**Result: PARTIAL**

### Refinement 4 – Preventing Immediate Code for Explicit Difficulty

A final targeted refinement was introduced.

When the learner explicitly expresses confusion, frustration, anxiety, low confidence, or feeling overwhelmed, the first Supportive response should not provide code, a code block, or a detailed technical example unless the learner specifically asks for code.

Instead, the first response should begin with reassurance and use a simple conceptual explanation or everyday analogy.

This restriction applies to the initial Supportive response to explicit learner difficulty. It does not prevent the companion from providing code later when the learner requests it or demonstrates readiness for additional detail.

### Validation Result

The recursion test was repeated after this refinement.

The resulting response:

- remained in the Supportive style;
- did not provide a code block;
- used a simpler conceptual explanation;
- used an everyday analogy;
- reduced the immediate technical load;
- and provided a more manageable introduction to the concept.

This result was considered:

**PASS ✓**

### Generalisation Test

To check whether the refinement was specific only to recursion, a different learning topic was tested.

The learner stated:

> "I'm trying to understand loops, but I keep getting confused. I feel like I'm not good at programming."

The adaptive selector selected:

**Supportive ✓**

The generated response:

- acknowledged the learner's low confidence;
- provided natural reassurance;
- avoided immediately presenting code;
- used a simple analogy to explain repetition;
- provided a manageable conceptual explanation;
- and encouraged the learner to continue thinking about the concept.

This test was also considered:

**PASS ✓**

### Interpretation

The refinement process showed that interaction-style validation required evaluating both:

1. whether the adaptive selector chose the intended style; and
2. whether the generated response actually demonstrated the intended behaviour of that style.

For the tested cases, the final Supportive prompt produced a clearer distinction between emotional/learning support and direct technical instruction.

The final behaviour was achieved through prototype-driven prompt refinement. The specific progressive scaffolding sequence and the restriction on immediate code were researcher design decisions based on observed prototype behaviour rather than direct prescriptions from the literature.
## 14. Directive Interaction Validation

### Validation Objective

After validating the refined Supportive behaviour, the same adaptive session was continued to examine whether the system could switch from Supportive to Directive when the learner's current need changed.

The purpose was to test Directive behaviour under two different types of learner request:

1. an explicit request for step-by-step guidance;
2. a normal request for a direct conceptual comparison.

### Test 1 – Explicit Step-by-Step Request

Following the Supportive interaction about loops, the learner asked:

> "Okay, can you explain step by step how a for loop works?"

The adaptive selector classified the turn as:

**Directive ✓**

The response provided:

- a direct explanation of a `for` loop;
- a simple code example;
- an ordered step-by-step breakdown;
- an explanation of the loop variable and `range(3)`;
- and an explanation of when the loop stops.

### Interpretation

The selected style matched the learner's explicit request for structured guidance.

The response was longer than some previous responses, but this was considered appropriate for this test because the learner had specifically requested a step-by-step explanation.

Therefore, response length alone was not treated as a problem in this case.

**Result: PASS ✓**

### Test 2 – Direct Comparison Request

The same conversation was continued with:

> "What is the difference between a for loop and a while loop?"

The adaptive selector again classified the turn as:

**Directive ✓**

The response directly explained the main difference between the two loop types and provided examples for each.

The response was somewhat detailed, but the additional information remained relevant to the learner's comparison request. No significant Directive-style problem was identified that required prompt refinement at this stage.

**Result: PASS ✓**

### Turn-by-Turn Behaviour

These tests also demonstrated that the system could move from the previous Supportive interaction into Directive interaction when the learner changed from expressing difficulty to explicitly requesting information and guidance.

Observed transition:

**Supportive → Directive**

The second Directive turn also showed that the selector could remain Directive when the learner continued to request direct explanatory information:

**Supportive → Directive → Directive**

### Interpretation

For the tested dialogue, the Directive style behaved as intended when the learner requested:

- explicit step-by-step guidance; and
- a direct conceptual comparison.

The tests also highlighted that response length should be interpreted in relation to the learner's request. A relatively detailed response may be appropriate when the learner explicitly asks for structured or comparative explanation.

No Directive prompt modification was made as a result of these tests.
## 15. Socratic Interaction Validation

### Validation Objective

After the Supportive and Directive tests, the same adaptive conversation was continued to examine whether the system could recognise a learner's emerging understanding and switch to Socratic interaction.

The learner had already received direct explanations about `for` and `while` loops. The next test therefore focused on whether the learner's own interpretation of that information would be recognised as an opportunity for reasoning rather than another request for direct explanation.

### Test – Learner Checks Emerging Understanding

The learner stated:

> "I think a for loop is better when I already know how many times something should repeat. Am I thinking about it correctly?"

The adaptive selector classified the turn as:

**Socratic ✓**

The AI responded:

> "Yes, that's a useful rule of thumb. What kind of situation can you think of where you would not know in advance how many repetitions are needed?"

### Response Behaviour

The response demonstrated the intended Socratic behaviour in several ways:

- it acknowledged the useful part of the learner's current understanding;
- it did not repeat the complete explanation of `for` and `while` loops;
- it did not immediately provide the next answer;
- it introduced one focused question;
- and it encouraged the learner to reason about a situation in which the number of repetitions would not be known in advance.

This allowed the learner's own reasoning to remain central to the interaction.

**Result: PASS ✓**

### Adaptive Transition Across the Same Session

This test was particularly useful because it occurred in the same conversation as the previous Supportive and Directive tests.

The observed sequence was:

1. Learner expressed confusion and low confidence about loops → **Supportive**
2. Learner requested a step-by-step explanation → **Directive**
3. Learner requested a direct comparison → **Directive**
4. Learner expressed and checked an emerging understanding → **Socratic**

Observed adaptive sequence:

**Supportive → Directive → Directive → Socratic**

### Interpretation

For this tested dialogue, the adaptive system demonstrated that the selected interaction style could change within the same session according to the learner's current interaction need.

The Socratic turn also provided validation for the earlier refinement that expanded Socratic classification to recognise simple and natural expressions of emerging understanding.

The learner did not need to use sophisticated reasoning language. A short statement expressing an interpretation and asking whether it was correct was sufficient for the selector to identify an opportunity for Socratic interaction.

This result supports the intended turn-by-turn adaptive behaviour for the tested interaction.

However, this successful Socratic entry did not establish that subsequent Socratic turns would always be classified correctly. The follow-up limitation identified in Prototype Observation 3 remains an open refinement issue.
## 16. Refinement 3 – Distinguishing Socratic Cognitive Uncertainty from Emotional Difficulty

### Reason for the Refinement

Prototype Observation 3 revealed a contextual classification problem during an active Socratic interaction.

The AI had asked the learner a reasoning question. The learner responded:

> "I'm not sure. I can't think of an example."

The selector classified this turn as:

**Supportive**

However, the learner was not expressing frustration, anxiety, discouragement, low confidence, or feeling overwhelmed. The learner was simply unable to answer the preceding reasoning question.

Under the intended Socratic interaction design, the expected behaviour was:

**Question → learner is stuck → small scaffold or hint → another focused question**

Therefore, a targeted refinement was introduced to distinguish cognitive uncertainty during a Socratic reasoning process from emotional difficulty requiring Supportive interaction.

### Refinement 3

The context rules in `adaptiveStyleSelector.js` were extended with a Socratic follow-up interpretation rule.

The refinement clarified that short statements such as:

- "I'm not sure."
- "I don't know."
- "I can't think of an example."

should not automatically be treated as Supportive cues.

When such a message is a direct response to a preceding reasoning question, the selector may use that immediately preceding interaction to interpret the learner's current need.

If the learner is unable to answer the reasoning question but does not currently express emotional distress, the intended classification is Socratic. This allows the Socratic interaction to continue through a small hint, scaffold, or simpler focused question.

If the learner instead expresses frustration, anxiety, discouragement, low confidence, or feeling overwhelmed, Supportive remains the intended style.

The refinement also explicitly stated that this rule must not make Socratic interaction persistent. If the learner changes their current need, the selector should change styles accordingly.

### Retest of the Original Failure Case

A fresh session was started after restarting the backend and Unity Play Mode.

The interaction began with a direct information request:

> "Can you explain the difference between a for loop and a while loop?"

Selected style:

**Directive ✓**

The learner then checked a simple emerging understanding:

> "So a for loop is used when I know how many times I want to repeat something?"

Selected style:

**Socratic ✓**

The AI acknowledged the learner's understanding and asked a reasoning question about choosing a loop for repeatedly asking for a password until the correct password was entered.

The learner then responded with the original type of failure case:

> "I'm not sure. I can't think of an example."

After Refinement 3, the selected style was:

**Socratic ✓**

Instead of switching to Supportive, the AI provided a small scaffold by relating the situation to a `while` loop and then returned the reasoning task to the learner with a focused question about the loop condition.

The interaction therefore followed:

**Socratic question → learner stuck → Socratic scaffold → focused question**

**Result: PASS ✓**

### Continued Socratic Reasoning Test

The learner then responded:

> "I think it should be while the password is incorrect."

The selector remained:

**Socratic ✓**

The AI acknowledged the learner's reasoning and continued with another focused question about what should happen inside the loop.

This showed that the learner could continue reasoning after receiving the scaffold.

**Result: PASS ✓**

### Boundary Test 1 – Request for Direct Explanation

A further test examined whether Refinement 3 had accidentally made Socratic interaction persistent.

The learner explicitly requested direct help:

> "I don't understand. Can you just explain it to me?"

The selector changed to:

**Directive ✓**

The AI then provided a direct explanation and code example.

This demonstrated that the selector did not remain Socratic simply because the preceding interaction had been Socratic.

**Result: PASS ✓**

### Boundary Test 2 – Emotional Difficulty

The learner then stated:

> "This is getting frustrating. I feel like I'm not good at this."

The selector changed to:

**Supportive ✓**

The response acknowledged the learner's frustration, provided reassurance, simplified the concept, and avoided immediately increasing the technical complexity.

This demonstrated that the new Socratic follow-up rule did not prevent the selector from recognising genuine emotional or confidence-related difficulty.

**Result: PASS ✓**

### Validation Summary

The tested adaptive sequence was:

**Directive → Socratic → Socratic → Socratic → Directive → Supportive**

The tests demonstrated three important distinctions:

- difficulty answering an active reasoning question without emotional distress → **Socratic**
- explicit request for direct explanation → **Directive**
- explicit frustration or low confidence → **Supportive**

Before Refinement 3:

**Socratic → learner unable to answer → Supportive ✗**

After Refinement 3:

**Socratic → learner unable to answer → Socratic scaffold ✓**

### Interpretation

Refinement 3 addressed the specific contextual limitation identified in Prototype Observation 3 for the tested dialogue.

Importantly, the refinement did not make the previous interaction style automatically persistent. The preceding interaction was used only when necessary to interpret the meaning of an otherwise ambiguous learner response.

The latest learner message remained the primary evidence for the style-selection decision.

The successful boundary tests also showed that the selector could leave Socratic interaction when the learner's current need changed to either direct explanation or emotional support.

The Socratic follow-up interpretation rule is a researcher design refinement derived from prototype testing. The current validation provides evidence for the tested interaction patterns but does not establish correct classification for every possible learner utterance.

