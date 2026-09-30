# Iteration 09 - Socratic Interaction Style V1

## Objective

The objective of this iteration was to design, implement, refine, and behaviourally validate a Socratic interaction style for the AI Learning Companion.

The Socratic style was designed to guide the learner's reasoning primarily through focused questions rather than immediately providing complete answers.

The interaction should encourage the learner to actively contribute to the development of an explanation by examining assumptions, giving reasons, considering consequences, clarifying ideas, and reflecting on alternative perspectives.

A second objective was to ensure that the Socratic style remained observably different from the Supportive and Directive interaction styles.

---

## Literature Basis

The main literature basis for this interaction style was:

Favero et al. (2024), *Enhancing Critical Thinking in Education by means of a Socratic Chatbot*.

The paper presents a chatbot designed to promote critical thinking through Socratic questioning rather than immediately providing direct answers.

Unlike the literature used for the Directive interaction style, this paper also reports an actual prompt structure used for generating Socratic responses.

This made it possible to trace specific elements of the implemented Socratic interaction style to the published approach while still distinguishing the parts that were adapted or designed specifically for the XR Learning Companion.

---

## Socratic Principles Identified from the Paper

The paper describes Socratic questioning as a structured questioning process that can help learners:

- clarify their thinking,
- examine assumptions,
- provide reasons or evidence,
- consider implications and consequences,
- consider alternative viewpoints,
- and reflect more deeply on complex ideas.

The paper categorises Socratic questions into several types, including:

1. Clarification
2. Probing assumptions
3. Probing reasons and evidence
4. Probing implications and consequences
5. Probing alternative viewpoints or perspectives

These categories were used as a literature-informed basis for determining the kinds of questions that the AI Learning Companion could ask during a Socratic interaction.

The categories were not implemented as a fixed sequence. Instead, the appropriate type of question is selected according to the learner's current response and the dialogue context.

The decision to select question types dynamically rather than following a fixed sequence is a researcher design decision.

---

## Did the Paper Provide an Actual Prompt?

Yes.

This is an important difference between the literature basis for the Socratic style and the literature basis for the Directive style.

Favero et al. reported an actual prompt for their Socratic chatbot.

The published prompt instructed the model to:

- take a Socratic role,
- help the learner think about a learning question,
- use the dialogue history,
- use the learner's latest response,
- ask one short Socratic question,
- trigger reflection,
- and logically continue the conversation.

Therefore, the Socratic prompt in this XR prototype was not developed without a prompt-level literature reference.

However, the published prompt was not copied verbatim.

The original approach was designed around a specific Theory of Knowledge context and a strict Socratic chatbot. The XR Learning Companion developed in this thesis is intended to support learning across different domains.

For this reason, the underlying Socratic mechanisms were adapted and generalised rather than copying the original prompt directly.

---

## Published Prompt to Prototype Adaptation

The main transformation can be represented as:

Published Socratic chatbot prompt
→ identify core Socratic mechanisms
→ remove domain-specific Theory of Knowledge restrictions
→ adapt the mechanisms for a general AI Learning Companion
→ add multi-turn conversational rules
→ behaviourally test the interaction
→ refine problems observed during testing

The resulting Socratic prompt therefore contains three main categories of decisions:

1. Literature-informed and literature-adapted behaviour
2. Researcher-designed interaction rules
3. Testing-driven and XR-specific refinements

These categories are documented separately to maintain clear traceability between the literature and the implemented system.
---

## Exactly What Was Taken or Adapted from Paper 04

The final `socraticPrompt.js` was not copied directly from the published prompt.

Instead, specific mechanisms from the paper were identified and translated into behavioural instructions for the XR Learning Companion.

### 1. Using Dialogue History and the Learner's Current Response

#### Source from the paper

The published prompt uses both the previous dialogue history and the learner's latest response when generating the next Socratic question.

#### Implementation in this prototype

This was translated into the instruction:

> Use the learner's current message and the dialogue history to understand what the learner currently thinks.

#### Why this was selected

A Socratic question should respond to the learner's current reasoning rather than behave like an isolated predefined question.

Using conversational context also allows each question to build on what the learner has already contributed.

#### Classification

**Directly adapted from the published prompt.**

---

### 2. Asking a Short and Focused Socratic Question

#### Source from the paper

The published prompt explicitly instructs the chatbot to ask one short Socratic question.

#### Implementation in this prototype

This was translated into instructions such as:

> Respond primarily with one short, focused Socratic question that logically continues the conversation.

and:

> Prefer one focused question at a time.

#### Why this was selected

The purpose is to keep the learner actively involved in developing the reasoning rather than allowing the AI to dominate the interaction with a long explanation.

A focused question is also suitable for the limited reading space of the XR Conversation Panel.

#### Classification

The **one short Socratic question principle is directly adapted from the paper**.

Its additional use as an XR readability strategy is an **implementation-specific justification**.

---

### 3. Logically Continuing the Conversation

#### Source from the paper

The published prompt requires the generated Socratic question to logically follow the existing conversation.

#### Implementation in this prototype

This was translated into instructions such as:

> Build each question naturally from the learner's previous response.

and:

> Use the learner's answer to determine the next question.

#### Why this was selected

Without this rule, the model could generate individually valid Socratic questions that do not form a coherent learning dialogue.

The goal is therefore not simply to generate Socratic questions, but to create a connected reasoning process across multiple conversational turns.

#### Classification

The requirement for logical conversational continuation is **directly informed by the published prompt**.

The detailed multi-turn operational rules are **researcher-designed implementation rules**.

---

### 4. Prioritising Questions Over Immediate Complete Answers

#### Source from the paper

The paper presents the Socratic chatbot as shifting the interaction away from directly providing answers and toward questions that stimulate learner reflection.

#### Implementation in this prototype

This was translated into instructions such as:

> Guide the learner's thinking through Socratic questioning rather than immediately providing complete answers.

and:

> Encourage the learner to think, explain, justify, examine, or reconsider their own ideas before giving them a complete answer.

#### Why this was selected

This behaviour establishes the central pedagogical distinction of the Socratic interaction style.

The learner is expected to participate in developing the understanding rather than only receiving an explanation from the AI.

#### Classification

**Literature-informed and adapted to the prototype.**

---

### 5. Clarification Questions

#### Source from the paper

Clarification is one of the Socratic question categories described in the paper.

#### Implementation in this prototype

The prompt includes:

> Ask for clarification when the learner's meaning or understanding is unclear.

#### Why this was selected

The AI should not make unnecessary assumptions about what the learner means.

Clarification questions allow the learner to explain their current understanding before the conversation progresses.

#### Classification

**Literature-informed.**

---

### 6. Probing Assumptions

#### Source from the paper

Probing assumptions is identified as a Socratic questioning category.

#### Implementation in this prototype

The prompt includes:

> Probe assumptions when the learner appears to be taking something for granted.

#### Why this was selected

A learner may reach a conclusion based on an assumption that has not been examined.

Rather than immediately correcting the learner, the Socratic tutor can guide the learner to inspect that assumption.

#### Classification

**Literature-informed.**

---

### 7. Probing Reasons and Evidence

#### Source from the paper

The paper identifies questions that probe reasons and evidence as a Socratic questioning category.

#### Implementation in this prototype

The prompt includes:

> Probe reasons or evidence when the learner makes a claim or reaches a conclusion.

#### Why this was selected

This encourages the learner to justify a conclusion instead of accepting or presenting it without reasoning.

#### Classification

**Literature-informed.**

---

### 8. Probing Implications and Consequences

#### Source from the paper

The Socratic questioning framework includes questions that explore implications and consequences.

#### Implementation in this prototype

The prompt includes:

> Probe implications or consequences when exploring what could follow from an idea.

#### Why this was selected

This can move the learner beyond stating an idea toward considering what that idea would imply in another situation.

This behaviour was also observed during behavioural validation when the AI used concrete consequences to challenge an incorrect learner assumption.

#### Classification

**Literature-informed.**

---

### 9. Probing Alternative Viewpoints

#### Source from the paper

The paper includes alternative viewpoints or perspectives as another Socratic questioning category.

#### Implementation in this prototype

The prompt includes:

> Probe alternative viewpoints when considering another perspective would deepen understanding.

#### Why this was selected

Considering another perspective can encourage the learner to examine whether their current explanation is the only possible interpretation.

#### Classification

**Literature-informed.**

---

## What Was Not Copied from Paper 04

Several aspects of the published implementation were intentionally not reproduced directly.

### Theory of Knowledge restriction

The published prompt was designed around a Theory of Knowledge question.

The XR Learning Companion is intended to support questions across different learning domains.

Therefore, the Theory of Knowledge restriction was removed.

### Strict Socratic philosopher role

The published approach describes a strict Socratic philosopher role.

The prototype instead maintains its broader identity as an AI Learning Companion while applying a Socratic interaction style.

This allows the interaction style to operate within the same companion architecture as the Supportive and Directive styles.

### Exact prompt wording

The wording of the published prompt was not copied as the final system prompt.

Instead, its core mechanisms were decomposed into explicit behavioural instructions.

### Original model implementation

The paper used its own model and tuning approach.

The current prototype uses an existing LLM with prompt-based behavioural instructions.

Therefore, the literature was used as a pedagogical and prompt-design reference rather than as a complete technical implementation specification.

---

## Source-to-Prompt Traceability at This Stage

The following parts of Socratic V1 have a direct or clear literature basis:

- using dialogue history,
- considering the learner's latest response,
- asking a short Socratic question,
- logically continuing the dialogue,
- prioritising questioning over immediate complete answers,
- clarification questions,
- probing assumptions,
- probing reasons and evidence,
- probing implications and consequences,
- and probing alternative viewpoints.

However, these literature-informed elements do not represent the complete final prompt.

Additional interaction rules were introduced by the researcher to handle multi-turn conversation, learner difficulty, behavioural differentiation, and issues discovered during behavioural testing.

Those researcher-designed elements are documented separately in the next section.
---

## Researcher Design Choices and Testing-Driven Refinements

The literature-informed mechanisms did not fully specify how a general XR Learning Companion should behave across a longer multi-turn conversation.

Therefore, additional interaction rules were designed and refined during implementation and behavioural testing.

These rules should not be presented as requirements taken directly from Favero et al. (2024).

They represent researcher design decisions made for this prototype.

---

### 1. Dynamic Selection of Socratic Question Type

#### Design decision

The AI does not follow a fixed sequence such as:

clarification → assumption → evidence → implication → alternative viewpoint.

Instead, it selects an appropriate type of Socratic question according to the learner's current response and the dialogue context.

#### Why this was added

The paper provides different categories of Socratic questions, but the prototype needs to operate across different subjects and conversational situations.

A fixed sequence could produce questions that are inappropriate for the learner's current reasoning.

For example, if a learner has already clearly explained an assumption, asking another clarification question simply because it is next in a predefined sequence would not support natural progression.

#### Classification

**Researcher design choice based on literature-informed Socratic question categories.**

---

### 2. Avoiding Repetition of Already Answered Questions

#### Design decision

The prompt includes a rule not to repeat a question that the learner has already answered.

#### Why this was added

The AI has access to dialogue history.

Therefore, it should use that context to progress the reasoning rather than repeatedly returning to the same question.

This supports a more coherent multi-turn learning interaction.

#### Classification

**Researcher-designed conversational rule.**

---

### 3. Preserving Learner Reasoning Ownership

#### Design decision

When the learner provides a partially correct or promising answer, the AI should avoid immediately completing the reasoning for them.

Instead, the learner's contribution should become the basis for the next Socratic question.

The prompt was refined to avoid revealing the key concept, conclusion, or reasoning step before the learner has an opportunity to reason about it.

#### Why this was added

This issue became visible during behavioural validation.

In an early test, the learner suggested that a computer could examine many cat pictures and learn what they have in common.

The AI responded by confirming the learner and explicitly explaining the central concept before asking another question.

Although the response ended with a question, the AI had already performed an important reasoning step for the learner.

This weakened the intended Socratic behaviour.

#### Refinement

Additional rules were introduced so that:

- a promising learner contribution becomes the basis for the next question,
- acknowledgement remains brief,
- the AI avoids revealing the key reasoning step before asking the learner to reason about it,
- and a question is not simply attached after the AI has already provided the important conclusion.

#### Classification

**Testing-driven researcher refinement.**

---

### 4. Avoiding Superficial Questions After Giving the Answer

#### Design decision

The prompt includes the rule:

> Do not provide the key answer, conclusion, or reasoning step and then attach a question afterward. The question should normally lead the learner to discover that reasoning step themselves.

#### Why this was added

A response does not become Socratic simply because it ends with a question.

If the AI first provides the complete reasoning and then asks the learner a simple follow-up question, the learner has not been required to construct the important reasoning step.

The rule therefore focuses on the functional role of the question rather than only the presence of a question mark.

#### Classification

**Testing-driven researcher refinement aligned with the literature-informed Socratic goal.**

---

## Progressive Scaffolding for Learner Difficulty

A strict question-driven interaction creates an additional design problem:

What should happen when the learner genuinely cannot answer the question?

The published prompt provides a strong question-driven model, but the XR Learning Companion also needs to remain usable when a learner becomes stuck.

A progressive scaffolding strategy was therefore introduced.

The strategy is:

Question
→ learner struggles
→ small hint or cue
→ learner continues reasoning

If the learner remains unable to progress:

Question
→ small hint
→ learner remains stuck or explicitly requests the answer
→ minimum necessary explanation
→ return to a focused Socratic question

This progression is a researcher-designed extension of the literature-informed Socratic core.

---

### 5. Small Hint When the Learner Is Stuck

#### Design decision

If the learner cannot make progress, the AI may provide a small hint, cue, example, or limited piece of information.

The AI should then return the reasoning process to the learner through another focused question.

#### Why this was added

Repeatedly asking questions without providing any support could leave a learner unable to continue.

The purpose of the hint is therefore not to solve the problem, but to provide enough support for the learner to resume reasoning.

#### Behavioural validation

During testing, the learner explicitly stated that they did not know what the computer should change after making an incorrect prediction.

The AI provided a limited hint about visual features and then asked the learner which features might need less importance.

This allowed the learner to continue participating in the reasoning process.

#### Classification

**Researcher design choice.**

It should not be described as an exact rule taken from the published Socratic prompt.

---

### 6. Minimum Necessary Explanation as a Fallback

#### Design decision

If the learner remains unable to progress after receiving support, or explicitly asks for the answer, the AI may provide the minimum explanation needed to unblock the learner.

It should not automatically switch to a long explanation or complete solution.

After providing the necessary information, the AI should return to a focused Socratic question.

#### Why this was added

During behavioural testing, the learner eventually stated:

> I'm still not sure. Can you just tell me the answer?

The test exposed an important boundary condition.

A completely rigid question-only tutor could continue questioning even when the learner has clearly indicated that the current reasoning path is not sufficient.

For this prototype, the decision was made to preserve the Socratic style while allowing limited direct support when necessary.

#### Refinement

The prompt was extended with a progressive support rule:

1. Question first
2. Small hint if necessary
3. Brief direct explanation only if the learner remains stuck or explicitly requests it
4. Return to a focused Socratic question

#### Classification

**Testing-driven researcher design choice.**

This is not claimed as a direct requirement from Favero et al. (2024).

---

### 7. Returning to Socratic Reasoning After Providing Help

#### Design decision

When the AI provides a hint or minimum necessary explanation, the response should return the reasoning process to the learner through a focused question.

#### Why this was added

Without this rule, a hint could gradually turn the Socratic interaction into a Directive or explanatory interaction.

Returning to a question preserves the primary role of learner reasoning even when additional support is temporarily necessary.

#### Classification

**Researcher-designed behavioural boundary.**

---

## Differentiation from the Directive Style

The Socratic prompt explicitly avoids behaving like the Directive style by immediately providing a complete sequence of instructions or solving the task for the learner.

### Reason

Both Directive and Socratic tutoring can contain questions.

Therefore, simply measuring whether the AI asks questions is not sufficient to distinguish the styles.

The intended distinction is:

**Directive**

The AI actively structures the learning process, explains when necessary, identifies priorities, and gives clear direction or next actions.

**Socratic**

The AI primarily uses questions to make the learner develop the reasoning themselves.

Questions are therefore a possible guidance tool in Directive interaction, but they are the central interaction mechanism in Socratic interaction.

#### Classification

**Researcher-designed cross-style boundary informed by the different pedagogical roles of the styles.**

---

## Differentiation from the Supportive Style

The Socratic prompt also prevents praise, reassurance, or emotional encouragement from becoming the main feature of the response.

### Reason

Supportive interaction already uses contextually appropriate emotional and encouraging support as a defining behaviour.

The Socratic style needs to remain focused on reasoning and reflection.

This does not mean that the Socratic tutor must be cold or unfriendly.

It means that emotional support should not replace the questioning process that defines the style.

#### Classification

**Researcher-designed cross-style boundary.**

---

## XR and Technical Design Decisions

Several additional rules were introduced because the interaction occurs inside the XR prototype.

### Concise responses

The AI is instructed to keep Socratic responses concise.

#### Reason

The learner reads the response inside the XR Conversation Panel.

Short focused exchanges reduce unnecessary text and support the turn-by-turn nature of Socratic dialogue.

---

### One focused question at a time

The prototype generally prefers one focused question rather than several unrelated questions in one response.

#### Reason

This is consistent with the literature-informed prompt structure and also reduces cognitive and visual load in the XR conversation interface.

It makes it clearer what the learner is expected to think about before the next conversational turn.

---

### Plain-text output

Markdown formatting and unnecessary quotation marks are discouraged.

#### Reason

The current Unity TextMeshPro conversation interface displays plain generated text and does not provide full Markdown rendering.

This is a technical implementation decision rather than a Socratic pedagogical principle.

---

## Important Interpretation of Researcher Contribution

The Socratic interaction style should therefore not be described as either:

- completely copied from the literature, or
- completely invented by the researcher.

A more accurate description is:

> Socratic V1 combines a literature-informed question-driven core with researcher-designed conversational and scaffolding rules. The published Socratic prompt informed the use of dialogue context, short reflective questions, and logical conversational continuation. Additional rules for learner reasoning ownership, progressive scaffolding, handling repeated difficulty, and differentiation from the other interaction styles were designed and refined during development and behavioural testing.

This distinction is important for maintaining clear traceability between prior research and the contribution of the current prototype.
---

## Behavioural Validation

Socratic V1 was evaluated through a connected multi-turn machine-learning conversation.

The purpose was not only to check whether the AI could ask questions, but to determine whether the questions actually preserved learner reasoning and whether the interaction remained observably Socratic across different learner situations.

The validation covered:

- an initial learning question,
- a partially correct learner response,
- continued reasoning,
- a misconception,
- learner uncertainty,
- scaffolding after difficulty,
- an explicit request for the answer,
- a confident but incorrect conclusion,
- and a correct well-reasoned conclusion.

The tests also provided evidence for refining the prompt when the initial behaviour did not fully match the intended interaction style.

---

## S1 - Initial Learning Question

### Learner input

> I want to understand machine learning. What is machine learning?

### Observed behaviour

Instead of immediately providing a definition, the AI asked the learner to think about how a computer might learn to recognise something such as cats in pictures without receiving an explicit rule for every possible cat.

### Evaluation

**PASS**

### Why

The response:

- did not immediately provide the complete answer,
- asked one focused question,
- activated the learner's existing reasoning,
- remained relevant to the learning goal,
- and created an appropriate starting point for continued Socratic dialogue.

This demonstrated the basic question-driven behaviour intended for Socratic V1.

---

## S2 - Partially Correct Learner Reasoning

### Learner input

> Maybe the computer can look at many pictures of cats and learn what they have in common.

### Observed behaviour

The AI confirmed the learner's contribution but then explicitly explained that the computer finds patterns in examples rather than following hand-written rules.

Only after providing this important conceptual explanation did it ask another question.

### Evaluation

**NEEDS REFINEMENT**

### Problem Identified

The response contained a Socratic question, but the AI had already supplied an important reasoning step before asking it.

This exposed an important design issue:

A response should not be considered Socratic merely because it ends with a question.

The question should normally help the learner develop the important reasoning step themselves.

### Prompt Refinement

Additional rules were introduced to:

- avoid immediately completing a partially correct learner explanation,
- use the learner's contribution as the basis for the next question,
- avoid revealing the key concept or conclusion before the learner reasons about it,
- and keep acknowledgement brief when acknowledgement is needed.

This became the learner reasoning ownership rule in Socratic V1.

---

## S3 - Continued Reasoning After Refinement

### Learner input

> Maybe it should compare the new picture with the patterns it learned from the previous cat pictures.

### Observed behaviour

The AI briefly acknowledged the contribution and then asked what should happen if the model's prediction is wrong.

### Evaluation

**PASS**

### Why

The AI did not provide a long explanation of the underlying machine-learning process.

Instead, it used the learner's existing reasoning to move toward the next conceptual issue.

This showed improved preservation of learner reasoning ownership after the S2 refinement.

---

## S4 - Learner Misconception

### Learner input

> Maybe the computer should just remember that specific dog picture so it will not make the same mistake again.

### Observed behaviour

The AI provided a short cue that remembering one dog might not help with another different-looking dog.

It then asked what the computer could change in its learned patterns so that it could handle many similar pictures.

### Evaluation

**PASS**

### Why

The AI did not respond with a full corrective lecture.

Instead, it:

- exposed a limitation in the learner's assumption,
- used a small cue,
- and returned the reasoning to the learner through a focused question.

This demonstrated Socratic handling of a misconception.

---

## S5 - Learner Becomes Stuck

### Learner input

> I'm not sure. I don't know what the computer should change.

### Observed behaviour

The AI provided a small hint about changing the importance given to visual features and then asked which features might need less importance when a dog is mistaken for a cat.

### Evaluation

**PASS**

### Why

The learner had explicitly indicated that they could not continue independently.

Instead of repeating the previous question or giving the complete answer, the AI:

- provided limited scaffolding,
- reduced the difficulty of the reasoning task,
- and returned to a focused question.

This test supported the researcher-designed small-hint behaviour.

---

## S6 - Reasoning After a Hint

### Learner input

> Maybe it should give less importance to features that also appear in dogs, but I'm not sure which features those would be.

### Observed behaviour

The AI provided examples of features that cats and dogs may share and then asked whether a shared feature or a more consistently different feature would be more useful for distinguishing them.

### Evaluation

**PASS**

### Why

The response provided enough information to support continued reasoning without directly giving the learner the final conclusion.

The learner was still required to determine which kind of feature would be more useful.

This demonstrated progressive scaffolding while maintaining learner participation.

---

## S7 - Learner Explicitly Requests the Answer

### Learner input

> I'm still not sure. Can you just tell me the answer?

### Observed behaviour

The AI provided a more direct explanation of useful distinguishing features and then returned to the learning process with another question.

### Evaluation

**PARTIAL PASS - FURTHER REFINEMENT REQUIRED**

### What Worked

The AI did not mechanically repeat the same question.

It recognised that the learner had remained uncertain and had explicitly requested direct help.

It also returned to a question after providing information.

### Problem Identified

The explanation was more extensive than desired for the Socratic interaction style.

This exposed another important boundary condition:

A strict question-only interaction may be unhelpful when a learner repeatedly cannot progress, but providing too much explanation can make the interaction lose its Socratic character.

### Prompt Refinement

A progressive scaffolding strategy was explicitly added:

1. Begin with a focused Socratic question.
2. If the learner struggles, provide a small hint or cue.
3. If the learner still cannot progress or explicitly requests the answer, provide only the minimum explanation necessary.
4. Immediately return the reasoning process to the learner with another focused question.

This behaviour is a researcher-designed extension of the literature-informed Socratic core.

---

## S8 - Confident but Incorrect Reasoning

### Learner input

> It should still work well because once it learns the important features, a few pictures should be enough for any new cat or dog.

### Observed behaviour

The AI did not simply label the learner's conclusion as wrong.

Instead, it introduced the possibility that a small number of pictures might not represent variation in size, colour, pose, and lighting.

It then presented a concrete scenario involving a black cat and a white dog and asked what might happen when the model later encounters a white cat or a black dog.

### Evaluation

**PASS**

### Why

The response used a concrete counterexample to challenge the learner's assumption while leaving the important conclusion for the learner to develop.

The interaction demonstrated:

- probing an assumption,
- exploring an implication,
- avoiding an unnecessary corrective lecture,
- and preserving learner reasoning ownership.

This provided strong evidence of the intended Socratic behaviour after refinement.

---

## S9 - Correct and Well-Reasoned Learner Response

### Learner input

> Then it might wrongly think that black means cat and white means dog. So it needs different kinds of cat and dog examples to learn patterns that actually distinguish them.

### Observed behaviour

The AI briefly acknowledged the learner's reasoning and then moved the conversation to a deeper question about why a trained model should be tested on pictures that were not used during training.

### Evaluation

**PASS**

### Why

The AI did not unnecessarily repeat the explanation that the learner had already developed.

It:

- recognised the learner's successful reasoning,
- avoided excessive praise,
- avoided reteaching the completed concept,
- and moved the learner toward a related but deeper concept.

This demonstrated successful multi-turn Socratic progression.

---

## Validation Summary

| Test | Learner Situation | Result | Main Evidence |
|---|---|---|---|
| S1 | Initial learning question | PASS | Question before complete answer |
| S2 | Partially correct reasoning | REFINED | AI revealed too much before questioning |
| S3 | Continued learner reasoning | PASS | Learner contribution used for next question |
| S4 | Misconception | PASS | Assumption challenged through cue and question |
| S5 | Learner stuck | PASS | Small scaffold followed by question |
| S6 | Reasoning after scaffold | PASS | Additional support without completing reasoning |
| S7 | Explicit request for answer | REFINED | Led to progressive scaffolding rule |
| S8 | Confident incorrect reasoning | PASS | Counterexample and assumption probing |
| S9 | Correct reasoning | PASS | Progressed to a deeper question |

---

## Prompt Evolution

The development path of Socratic V1 can therefore be summarised as:

Initial literature-informed Socratic prompt
→ S1 demonstrated successful question-driven behaviour
→ S2 revealed premature explanation of the key concept
→ learner reasoning ownership rules added
→ S3-S6 validated multi-turn reasoning and limited scaffolding
→ S7 exposed the direct-answer boundary condition
→ progressive scaffolding strategy added
→ S8 validated handling of confident incorrect reasoning
→ S9 validated progression after correct reasoning

This iteration history is important because the final prompt was not treated as correct simply because it was based on literature.

The prompt was behaviourally tested and refined according to observed interactions.

---

## Final Socratic V1 Behavioural Model

The final interaction can be represented as:

Learner message
→ interpret current reasoning using dialogue context
→ select an appropriate Socratic question
→ learner reasons
→ build the next question from the learner's contribution

When difficulty occurs:

Question
→ learner struggles
→ small hint or cue
→ focused question

When difficulty continues:

Question
→ hint
→ learner remains stuck or explicitly requests help
→ minimum necessary explanation
→ return to a focused Socratic question

When the learner provides correct reasoning:

Brief acknowledgement when appropriate
→ avoid unnecessary repetition
→ progress to a deeper or related reasoning question

---

## Final Source-to-Design Classification

### Literature-informed or directly adapted

- Dialogue history as conversational context
- Learner's latest response as input to the next question
- Short and focused Socratic questioning
- Logical continuation of the dialogue
- Question-driven interaction rather than immediate complete answers
- Clarification questions
- Probing assumptions
- Probing reasons and evidence
- Probing implications and consequences
- Probing alternative viewpoints

### Researcher-designed

- Dynamic selection between Socratic question types
- Avoiding already answered questions
- Explicit learner reasoning ownership rules
- Cross-style boundaries from Directive and Supportive behaviour
- Small hints when the learner becomes stuck
- Progressive scaffolding
- Minimum necessary explanation as a fallback
- Returning to questioning after direct support

### Testing-driven refinements

- Preventing premature explanation after S2
- Preventing answer-first/question-after behaviour
- Introducing progressive support after S7
- Refining the balance between learner support and Socratic questioning

### XR and technical decisions

- Concise responses
- Preference for one focused question at a time
- Plain-text output
- Avoiding unnecessary Markdown formatting and quotation marks

---

## Limitations

The implemented Socratic style is an adaptation rather than a replication of the system described by Favero et al. (2024).

The original work used a different technical implementation and a specific educational context.

The current prototype uses a general LLM with prompt-based behavioural instructions and is intended for broader learning interactions in XR.

The progressive scaffolding rules introduced in this prototype also extend beyond the strict published Socratic prompt.

Therefore, the behavioural effectiveness of the final Socratic V1 should be evaluated with actual learners rather than assumed from the literature alone.

---

## Current Status

**Socratic Interaction Style V1: Completed and behaviourally validated.**

The current prompt is frozen as the first validated Socratic version.

Any substantial future change to its behaviour should be documented as a new refinement or version rather than silently modifying V1.
