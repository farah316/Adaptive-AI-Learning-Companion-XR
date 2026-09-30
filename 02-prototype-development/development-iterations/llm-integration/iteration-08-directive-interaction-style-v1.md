# Iteration 08 - Directive Interaction Style V1

## Objective

The objective of this iteration was to design and behaviourally validate a Directive interaction style for the AI Learning Companion.

The Directive style was intended to make the AI act as an active educational guide. Its main purpose is to provide clear structure, direction, prioritisation, and progression while helping the learner understand a topic or complete a learning task.

The style also needed to remain observably different from the Supportive and Socratic interaction styles.

---

## Literature Basis

The Directive interaction style was informed primarily by two papers reviewed during the thesis.

### Paper 02

Paper 02 describes directive guidance as an active tutoring approach in which the tutor provides the learner with a strategy for tackling a problem.

This informed the decision that the Directive AI should not only provide information, but should actively guide the learner toward an appropriate learning path.

### Paper 03

Paper 03 describes directive tutors as actively guiding learning in a predetermined direction, intervening when important content is missed, supporting step-by-step progression, and directing attention toward important conceptual relationships.

The paper also discusses a potential limitation of excessive directivity: too much tutor control may reduce learner autonomy and opportunities for self-regulated learning.

This informed the decision to make the Directive style structured and active without automatically completing the entire learning task for the learner.

---

## Important Source Distinction

No exact LLM prompt was copied from the Directive papers.

The papers provided pedagogical descriptions and characteristics of directive tutoring rather than the exact LLM prompt used in this prototype.

The Directive prompt implemented in this project was therefore designed by the researcher by translating literature-supported characteristics of directive tutoring into operational instructions for an LLM.

This distinction is important:

- The pedagogical principles are literature-informed.
- The exact wording and structure of `directivePrompt.js` are researcher-designed.
- Additional constraints related to XR readability, response length, natural conversational wording, and differentiation from the other interaction styles are implementation and design decisions made for this prototype.

---

## Literature-Informed Prompt Decisions

### 1. Active guidance

Prompt behaviour:

The AI takes an active guiding role rather than responding only as a conversational information source.

Justification:

Directive tutoring in the reviewed literature involves active tutor guidance and direction.

Purpose in this prototype:

This makes the Directive style recognisable through explicit educational guidance rather than emotional support or question-driven exploration.

---

### 2. Clear learning direction and prioritisation

Prompt behaviour:

The AI makes priorities and the learner's next direction clear when this supports understanding.

Justification:

The literature describes directive tutoring as guiding the learning process toward relevant concepts and goals.

Purpose in this prototype:

The learner should understand what is important now and what should be addressed next.

---

### 3. Logical and structured progression

Prompt behaviour:

Complex concepts and tasks are organised into manageable stages or steps when appropriate.

Justification:

Directive tutoring is associated with structured progression and active guidance through the learning process.

Purpose in this prototype:

The learner receives an understandable path through a complex task instead of an unstructured explanation.

---

### 4. Redirection when important content is missed

Prompt behaviour:

If the learner omits an important concept, follows an incorrect sequence, or moves in an unproductive direction, the AI redirects the learner toward the relevant concept or step.

Justification:

The reviewed directive tutoring literature describes tutor intervention when important content is missed and guidance toward relevant conceptual relationships.

Purpose in this prototype:

The Directive tutor should actively prevent the learner from continuing along an inappropriate learning path.

---

### 5. Focused guiding questions

Prompt behaviour:

Questions may be used when they help direct attention toward an important concept or next action, but questions are not the primary interaction mechanism.

Justification:

Directive guidance can include questions that direct learner attention while maintaining an active tutor role.

Purpose in this prototype:

This preserves a distinction from the Socratic style, where questioning is the primary mechanism for developing learner reasoning.

---

## Researcher Design and Implementation Decisions

The following prompt rules were not taken directly from the Directive papers. They were introduced during the design and behavioural validation of the XR prototype.

### Progressive guidance instead of complete solutions

The AI provides the amount of guidance needed for the learner's current stage rather than automatically completing an entire multi-stage task.

Reason:

An early Directive test produced an excessively long response containing a complete machine-learning implementation and code when the learner had only asked what to do next.

The prompt was therefore refined so that the AI first provides a concise overview or current next step and allows the learner to continue the interaction.

This also helps avoid excessive tutor control, which is a concern discussed in the directive tutoring literature.

---

### Compact responses for the XR panel

The prompt prefers approximately 3-6 short sentences or a short list of approximately 3-5 steps unless additional detail is explicitly requested.

Reason:

This is an XR interface design decision rather than a requirement from the literature.

Long responses were difficult to read comfortably in the Conversation Panel and required excessive scrolling.

---

### No unnecessary code

The AI does not generate long code examples unless the learner explicitly requests code or code is necessary for the current learning step.

Reason:

During validation, the model generated a complete Python machine-learning example even though the learner had only requested guidance about what to do.

The restriction keeps the interaction focused on guidance rather than task completion.

---

### Natural variation in directive language

The AI should not repeatedly begin responses with fixed phrases such as:

- "Start with..."
- "Focus on..."
- "Next..."
- "Follow these steps..."

Reason:

Multi-turn testing showed that repeated directive openings made the interaction sound robotic and template-based.

The prompt was refined so that the educational direction remains clear while the wording varies naturally according to the conversation.

---

### Plain-text formatting

Markdown headings, decorative formatting, and unnecessary quotation marks are avoided.

Reason:

The current XR Conversation Panel displays plain text and does not render Markdown formatting appropriately.

This is an interface-specific implementation decision.

---

## Behavioural Validation

Directive V1 was tested through a connected multi-turn learning conversation.

The tests examined:

1. Starting a learning task and providing a structured learning path.
2. Maintaining conversational context when the learner already knew a prerequisite.
3. Explaining a concept while maintaining clear structure.
4. Redirecting a learner from an overly broad or incorrect approach.
5. Providing the appropriate next preparation steps.
6. Correcting an incorrect evaluation assumption and directing the learner toward appropriate model evaluation.

The validation also revealed two important issues that resulted in prompt refinement:

### Excessive implementation detail

An early response provided a complete machine-learning implementation and code.

Refinement:

Progressive guidance, response-length constraints, and restrictions on unnecessary code were added.

### Repetitive directive wording

Early multi-turn responses repeatedly began with phrases such as "Start with" and "Focus next on".

Refinement:

Natural language variation was added while preserving the active guiding behaviour.

After refinement, the Directive style demonstrated clear structure, prioritisation, active redirection, logical progression, and more natural conversational wording.

---

## Differentiation from Other Interaction Styles

The Directive style is intended to be identifiable through:

- active educational guidance,
- explicit priorities,
- structured progression,
- clear redirection,
- and indication of appropriate next actions.

It differs from the Supportive style because emotional support and encouragement are not its primary mechanism.

It differs from the Socratic style because learner reasoning through successive reflective questions is not its primary mechanism.

---

## Current Status

Directive Interaction Style V1: Completed and behaviourally validated.

The prompt is currently frozen as the first validated Directive version. Future changes should be treated as a new refinement or version rather than silently modifying V1.
