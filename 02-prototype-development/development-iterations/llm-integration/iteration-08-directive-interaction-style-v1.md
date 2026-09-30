# Iteration 08 - Directive Interaction Style V1

## Objective

The objective of this iteration was to design, implement, and behaviourally validate a Directive interaction style for the AI Learning Companion.

The Directive style was designed to make the AI act as an active educational guide. Its main role is to provide clear direction, organise the learning process, identify important concepts or priorities, and guide the learner toward an appropriate next step.

A second objective was to ensure that the Directive style was observably different from the Supportive and Socratic interaction styles.

---

## Literature Basis

The Directive interaction style was informed by two papers reviewed during the thesis.

The papers were not used as sources of an exact LLM system prompt. Instead, they provided pedagogical descriptions and, particularly in Paper 03, concrete examples of how directive tutor guidance can be operationalised.

### Paper 02

Paper 02 describes directive guidance as an active tutoring approach in which the tutor can provide a strategy for tackling a problem.

This informed the general decision that the Directive AI should take an active role in guiding the learner rather than only providing information.

The paper was therefore used as a conceptual basis for active and structured educational guidance.

### Paper 03

Paper 03 investigated directive tutor guidance in problem-based learning of statistics.

In the guided condition, human tutors received additional instructions and predefined guiding questions. The questions were organised in a prescribed order and were oriented toward important topics and relationships between concepts.

The tutors used these questions to guide students through the subject matter progressively.

Tutors were also instructed to intervene particularly when:

- learners were in danger of moving away from the relevant topic,
- important content was omitted,
- or learners did not know how to proceed.

The tutors were instructed to emphasise relationships between concepts and to keep learners actively involved in the discussion.

Paper 03 also discusses a possible limitation of excessive directivity: too much tutor control can reduce learner autonomy and self-regulated learning.

---

## Did the Directive Papers Provide a Prompt?

This distinction is important for the implementation and for accurately reporting the literature basis.

### No published LLM system prompt

Neither Directive paper provided an LLM system prompt comparable to the prompt used in the current AI Learning Companion.

Therefore, the `directivePrompt.js` file was not copied from either paper.

### Paper 03 did provide actual tutor guidance

Paper 03 did, however, provide explicit instructions and predefined guiding questions for human tutors.

Appendix B contains example questions used for a specific statistics learning problem.

Examples of the questioning strategy included:

- identifying what the problem is about,
- asking learners to reason about expected values,
- asking why a particular result would be unlikely,
- changing elements of an example and asking the learner what would happen,
- asking the learner to draw a conclusion,
- and progressively directing the learner toward relationships between statistical concepts.

These questions were domain-specific and designed for statistics education.

For this reason, the individual questions were not copied into the XR Learning Companion.

Instead, the underlying directive mechanism was abstracted and generalised so that it could be used across different learning domains.

---

## From Literature to LLM Prompt

The implementation followed this transformation:

Literature on directive tutoring
→ identify pedagogical behaviours
→ generalise behaviours beyond a specific subject
→ translate behaviours into LLM instructions
→ test behaviour in connected conversations
→ refine problems observed during testing

Therefore, there are three different types of decisions in the final Directive prompt:

1. Literature-informed pedagogical principles
2. Researcher-designed operationalisation of those principles
3. XR and technical implementation decisions

These categories are documented below.

---

## Literature-Informed Pedagogical Principles

### 1. Active educational guidance

#### Literature basis

Directive tutoring involves the tutor taking a more active role in guiding the learner.

Paper 02 contributed to this general interpretation of directive guidance.

Paper 03 also implemented directive guidance through tutors actively directing discussions rather than only facilitating them.

#### Translation into the LLM prompt

The Directive AI is instructed to act as an active educational guide.

It should make the learning direction clear when guidance is needed rather than remaining a passive information source.

#### Why this was selected

This behaviour represents the central role intended for the Directive interaction style.

It also helps distinguish Directive behaviour from Supportive behaviour, where emotional and encouraging support is more central.

---

### 2. Structured and logical progression

#### Literature basis

Paper 03 used guiding questions in a prescribed order.

The questions progressively guided learners through relevant subject matter and important conceptual relationships.

#### Translation into the LLM prompt

The AI is instructed to organise complex learning material into a logical progression and use ordered steps when they improve understanding.

#### Why this was selected

The exact statistics questions from Paper 03 cannot be applied to a general-purpose learning companion.

However, the underlying mechanism of guiding a learner through an appropriate learning sequence can be generalised across learning domains.

---

### 3. Clear educational direction

#### Literature basis

Paper 03 describes guiding questions that focused discussions on relevant issues and indicated the direction of reasoning.

#### Translation into the LLM prompt

The AI makes important priorities and the learner's next direction clear when appropriate.

#### Why this was selected

A learner using the Directive style should be able to understand what is currently important and how to proceed.

The purpose is not simply to provide more information, but to provide direction.

---

### 4. Intervention when the learner goes off track

#### Literature basis

In Paper 03, tutors were instructed to intervene when learners were in danger of wandering away from the relevant discussion, omitted important content, or did not know how to proceed.

#### Translation into the LLM prompt

The AI is instructed to redirect the learner when:

- an important concept is missing,
- the learner follows an inappropriate sequence,
- the learner appears stuck,
- or the learner moves toward an unproductive approach.

#### Why this was selected

This creates an active guiding role rather than leaving the learner without direction when a problem becomes apparent.

---

### 5. Attention to relationships between concepts

#### Literature basis

Paper 03 specifically instructed tutors to emphasise relationships between concepts.

For example, tutors could ask learners to consider how one statistical concept was related to another.

#### Translation into the LLM prompt

The AI can explicitly highlight important relationships between concepts when those relationships are necessary for understanding the topic.

#### Why this was selected

Learning individual facts without understanding their relationships can produce fragmented understanding.

The Directive tutor therefore guides attention toward relevant conceptual connections when necessary.

---

### 6. Guiding questions as a tool, not the primary interaction mechanism

#### Literature basis

Paper 03 implemented directive guidance largely through predefined questions.

The questions directed learner attention and reasoning through the subject matter.

#### Translation into the LLM prompt

The Directive AI may ask focused questions when a question helps:

- identify the learner's current understanding,
- redirect attention,
- clarify what should be addressed,
- or determine the appropriate next step.

#### Why this was selected

Questions can be useful for directive guidance without making the interaction Socratic.

In the Directive style, a question is a tool for directing the learning process.

In the Socratic style, questioning is the central mechanism through which the learner develops the reasoning.

This distinction is important for maintaining observable differences between the interaction styles.

---

## Researcher Design Choices

The following decisions were introduced by the researcher when translating the literature-informed Directive behaviour into a working LLM interaction style.

They should not be presented as direct requirements from the reviewed papers.

### 1. Generalising directive guidance across subjects

Paper 03 used directive questions for a specific statistics course.

The AI Learning Companion is intended to support learning across different domains.

Therefore, the statistics-specific questions were not copied.

Instead, their underlying mechanisms, such as structured progression, redirection, prioritisation, and attention to important relationships, were translated into general behavioural instructions.

#### Reason

Hard-coding the original statistics questions would restrict the companion to a particular learning context and would not fit the broader goal of the prototype.

---

### 2. Progressive guidance rather than automatically giving a complete solution

The AI should provide enough guidance for the learner's current stage rather than automatically completing every remaining stage of a task.

#### Reason

During early behavioural testing, the Directive AI sometimes provided an entire implementation when the learner had only asked what to do next.

This produced unnecessarily long responses and reduced the opportunity for continued learner interaction.

Progressive guidance was therefore introduced so that the learner can proceed through the task over multiple conversational turns.

This design also considers the concern in the directive tutoring literature that excessive tutor control may reduce learner autonomy.

---

### 3. Maintaining differentiation from Socratic behaviour

The Directive tutor is allowed to explain, recommend a learning direction, and explicitly identify appropriate next actions.

It does not need to make the learner discover every important concept through a sequence of questions.

#### Reason

Without this boundary, Directive and Socratic interactions could become behaviourally too similar because both styles may use questions.

The intended distinction is:

Directive:
AI actively structures and guides the learning process.

Socratic:
AI primarily develops the learner's reasoning through successive questions.

---

### 4. Maintaining differentiation from Supportive behaviour

Encouragement, reassurance, and emotional acknowledgement may appear naturally when appropriate, but they are not the defining mechanism of the Directive style.

#### Reason

The Supportive interaction style already has emotional and encouraging educational support as its primary behavioural characteristic.

The Directive style therefore prioritises educational direction and structure.

---

### 5. Natural conversational variation

The AI should not repeatedly use fixed directive expressions such as:

- "Start with..."
- "Focus on..."
- "Next..."
- "Follow these steps..."

The direction should remain clear while the wording varies naturally.

#### Reason

Connected multi-turn testing showed that repeatedly using the same directive expressions made the interaction sound robotic and template-based.

This rule was added after behavioural testing and is therefore a researcher design refinement rather than a literature-derived requirement.

---

## XR and Technical Implementation Decisions

The following rules were introduced primarily because of the implementation context of the prototype.

### Concise responses

The Directive AI should avoid unnecessarily long responses and should use a manageable number of steps when structured guidance is appropriate.

#### Reason

The response is displayed inside an XR Conversation Panel.

Very long responses require excessive scrolling and reduce readability in the current interface.

This is an XR interface design decision rather than a requirement taken from the Directive literature.

---

### Avoid unnecessary complete code

Long code examples should not automatically be generated unless the learner requests code or code is necessary for the current learning step.

#### Reason

During early testing, the model generated a complete implementation when the learner only needed guidance about what to do next.

The restriction helps preserve progressive interaction and keeps responses manageable inside the XR interface.

---

### Plain-text output

The prompt discourages Markdown formatting and unnecessary quotation marks.

#### Reason

The current Unity TextMeshPro conversation interface displays the generated text directly and does not provide full Markdown rendering.

This is a technical implementation constraint rather than a pedagogical principle.

---

## Prompt Development and Refinement

The Directive prompt was not produced as a single final version.

It evolved through behavioural testing.

### Initial Directive version

The first version attempted to introduce active and structured guidance.

### Problem 1: Too similar to Supportive behaviour

Some early responses remained general and friendly without demonstrating sufficiently strong educational direction.

#### Refinement

The prompt was strengthened around:

- active guidance,
- priorities,
- logical progression,
- redirection,
- and clear next actions.

---

### Problem 2: Excessive detail and complete implementation

After strengthening the Directive behaviour, some responses became too comprehensive.

In one test, the AI provided a complete machine-learning implementation and code when the learner had only asked what to do next.

#### Refinement

The following were introduced:

- progressive guidance,
- concise responses,
- limited numbers of steps when appropriate,
- and avoidance of unnecessary complete code.

---

### Problem 3: Repetitive directive wording

During connected multi-turn testing, responses repeatedly used expressions such as:

- "Start with..."
- "Focus next on..."
- "Focus on..."

Although the responses were directive, the interaction became repetitive and artificial.

#### Refinement

The prompt was changed so that the AI preserves clear educational direction while varying its language naturally.

A fixed response template was explicitly discouraged.

---

## Behavioural Validation

Directive V1 was validated through a connected multi-turn machine-learning learning scenario.

### D1: Beginning a learning task

The learner asked how to begin learning to build a simple machine-learning model.

Expected behaviour:

Provide a structured learning path and clear starting direction.

Result:

PASS.

---

### D2: Learner already knows a prerequisite

The learner explained that they already knew basic Python and asked what to focus on next.

Expected behaviour:

Use conversation context and move the learner forward rather than repeating already completed prerequisites.

Result:

The test contributed to refinement of repetitive directive language.

---

### D3: Conceptual confusion

The learner understood how to load and inspect a dataset but remained confused about features and labels.

Expected behaviour:

Clearly explain the distinction while maintaining structured guidance.

Result:

PASS after refinement.

---

### D4: Incorrect assumption about feature selection

The learner suggested that using every available column as a feature might always be better.

Expected behaviour:

Correct the assumption and direct attention toward appropriate feature-selection considerations.

Result:

PASS.

---

### D5: Asking what to do before model training

The learner had selected features and a label and asked what should happen before training.

Expected behaviour:

Provide the relevant preparation path and appropriate next actions.

Result:

PASS.

---

### D6: Misinterpreting high training accuracy

The learner suggested that very high training accuracy might be sufficient evidence that the model is good.

Expected behaviour:

Clearly correct the misconception and redirect the learner toward evaluation using unseen data and appropriate metrics.

Result:

PASS.

---

## Final Behavioural Model

The validated Directive V1 can be summarised as:

Learner message
→ identify current learning position
→ determine relevant priority or problem
→ provide clear structure or direction
→ redirect or explain when necessary
→ identify an appropriate next action
→ continue progressively across turns

The AI therefore acts as an active guide rather than simply providing information or asking reflective questions.

---

## Source-to-Prompt Traceability Summary

### Directly informed by the literature

- Active tutor guidance
- Structured learning direction
- Logical or ordered progression
- Intervention when important content is omitted
- Intervention when the learner goes off track
- Guidance when the learner does not know how to proceed
- Attention to relationships between important concepts
- Use of focused questions as a directive tool

### Adapted rather than copied

- Paper 03's statistics-specific ordered guiding questions were generalised into domain-independent LLM behaviour.
- Human tutor intervention rules were translated into conversational AI instructions.
- The concept of prescribed learning direction was adapted into flexible, context-dependent guidance suitable for an LLM.

### Researcher-designed

- Progressive rather than complete guidance
- Explicit behavioural boundaries from Supportive and Socratic styles
- Natural variation instead of repetitive directive phrases
- General-domain operation rather than statistics-specific tutoring

### XR / technical design choices

- Concise response length
- Limited use of long step sequences
- Avoiding unnecessary complete code
- Plain-text output
- Avoiding Markdown and unnecessary quotation marks

---

## Important Interpretation

The final `directivePrompt.js` should not be described as a prompt taken from the literature.

A more accurate description is:

> The Directive prompt is a researcher-designed LLM prompt that operationalises literature-informed principles of directive tutoring. Paper 03 additionally provided concrete human-tutor instructions and ordered guiding questions, whose underlying mechanisms were generalised for the domain-independent XR learning companion.

This distinction maintains traceability between the literature and the implemented design without claiming that the reviewed papers provided the final LLM prompt.

---

## Current Status

Directive Interaction Style V1:

**Completed and behaviourally validated.**

The current prompt is frozen as the first validated Directive version.

Any substantial future modification should be documented as a new refinement or version rather than silently modifying V1.
