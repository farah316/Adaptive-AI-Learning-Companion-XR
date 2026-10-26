# Adaptive Interaction Design Rationale

## Purpose

The Adaptive interaction mode was designed to allow learners to communicate naturally with the XR Learning Companion without requiring them to formulate questions in a predefined way.

The learner does not need to explicitly request a Supportive, Directive, or Socratic response. Instead, the adaptive system interprets the learner's current message and, when necessary, the recent conversation context to estimate the learner's current interaction need.

The purpose of adaptation is therefore not to detect specific keywords, but to select an educational interaction style that is appropriate for the current conversational situation.

---

## Adaptive Interaction Styles

The adaptive system can select one of three educational interaction styles:

### Supportive

Supportive interaction is intended for situations where the learner primarily needs emotional and learning support.

Relevant cues may include:

- frustration
- discouragement
- anxiety
- low confidence
- feeling overwhelmed
- repeated difficulty where reassurance and patient support may help

The Supportive style uses a warm and patient tone, reduces pressure, acknowledges difficulty when appropriate, and provides manageable learning support.

### Directive

Directive interaction is intended for situations where the learner primarily needs clear and explicit guidance.

Relevant situations may include:

- asking how to do something
- requesting steps or instructions
- asking what to do next
- requesting a clear explanation
- needing a specific action or procedure
- being stuck on a task and requiring direct guidance

The Directive style therefore prioritizes clarity, structure, and actionable guidance.

### Socratic

Socratic interaction is intended for situations where the learner is actively developing or testing their own understanding.

Relevant situations may include:

- reasoning through a concept
- exploring why something happens
- forming an inference or hypothesis
- comparing ideas
- reflecting on an explanation
- expressing partial understanding
- checking an interpretation they have started to form

Instead of immediately providing the complete answer, the Socratic style can use focused questions or small scaffolds to encourage further reasoning.

---

## Natural Conversation Rather Than Keyword Matching

The adaptive mechanism is not intended to operate as a simple keyword-based classifier.

For example, the word "confused" does not automatically require a Supportive response.

Consider the following examples:

**Example 1**

> "I keep getting confused and I feel like I'm not good at this."

The learner expresses both difficulty and low confidence. A Supportive interaction may therefore be appropriate.

**Example 2**

> "I'm confused about recursion. Can you explain exactly how it works?"

Although the learner mentions confusion, the primary current need is an explicit explanation. A Directive interaction may therefore be more appropriate.

**Example 3**

> "So does recursion mean that the function keeps calling itself until the base case is reached?"

The learner is testing an emerging understanding. A Socratic interaction may therefore be appropriate.

These examples illustrate that style selection depends on the meaning and purpose of the learner's current message rather than the presence of an individual word.

---

## Use of Conversation Context

The latest learner message is treated as the primary evidence for adaptive style selection.

Recent conversation context can be considered when it is necessary to interpret the latest message. This is particularly useful when the learner gives a short or ambiguous response such as:

> "I'm not sure."

Such a statement does not necessarily indicate emotional difficulty.

For example, if the learner says "I'm not sure" in response to a Socratic reasoning question, the system may continue with Socratic scaffolding by providing a smaller hint or a simpler question.

However, if the learner expresses discouragement, anxiety, low confidence, or feeling overwhelmed, Supportive interaction may become more appropriate.

Previous style selections should therefore not automatically determine the next style. The adaptive decision can change from one conversational turn to another as the learner's current interaction need changes.

---

## Handling Multiple Cues

A learner message may contain cues associated with more than one interaction style.

For example:

> "I don't understand this anymore and I'm getting frustrated. Just tell me what I should do next."

This message contains both an emotional cue and an explicit request for direct guidance.

In such situations, the adaptive selector is instructed to determine which interaction style best addresses the learner's primary current learning need.

This means that adaptive selection is contextual rather than based on a fixed one-to-one mapping between expressions and interaction styles.

---

## Adaptive Interaction Process

The conceptual interaction process is:

**Natural learner message + recent conversational context (when needed)**  
→ **Interpret the learner's current interaction need**  
→ **Select Supportive, Directive, or Socratic**  
→ **Apply the corresponding interaction-style prompt**  
→ **Generate the tutor response**

This separates the adaptive decision from the generation of the final educational response.

---

## Learner Freedom

Learners are not expected to learn special commands or formulate questions in a particular way for the adaptive mechanism to work.

They can interact naturally with the learning companion.

For example, a learner may:

- ask a direct question
- express uncertainty
- describe a problem
- make an incorrect assumption
- test an idea
- ask for instructions
- express frustration
- change their interaction need during the conversation

The adaptive mechanism attempts to interpret these naturally occurring conversational cues and select an appropriate educational interaction style for the current turn.

---

## Design Considerations and Limitations

Adaptive style selection should not be interpreted as a deterministic classification of the learner's psychological or emotional state.

The system does not diagnose the learner.

Instead, it interprets conversational cues expressed in the learner's messages and uses them to estimate which educational interaction style may be appropriate for the current interaction.

Some learner messages may reasonably support more than one pedagogical interpretation. Therefore, there may not always be one objectively correct style selection.

The LLM-based selector may also occasionally select a style that does not match the learner's actual intention. This is an important limitation of context-sensitive LLM-based adaptation and should be considered when evaluating the prototype.

The Manual interaction mode provides an alternative in which the learner can explicitly select the preferred interaction style.

---
## Adaptive Behaviour Test

A short conversational test was conducted to verify whether the Adaptive mode could change interaction styles within the same session as the learner's expressed interaction need changed.

The purpose of this test was not to evaluate learning outcomes, but to verify the intended behaviour of the adaptive style-selection mechanism during a continuous and natural conversation.

### Turn 1 — Supportive

The learner expressed difficulty and low confidence:

> "I am starting to feel like maybe I am just not good at learning this stuff. What should I do?"

**Selected style:** Supportive

The system responded with reassurance, reduced the perceived complexity of the situation, and offered manageable ways to continue.

This was consistent with the intended Supportive behaviour because the learner's primary need involved discouragement and low confidence.

### Turn 2 — Directive

Within the same conversation, the learner then changed the interaction need:

> "Thanks, I think I just need clear instructions now. Can you give me three simple steps to start learning it?"

**Selected style:** Directive

The system changed from Supportive to Directive and provided three structured steps.

This demonstrated that the previous Supportive selection did not persist automatically. The explicit request for clear instructions became the primary evidence for the new style-selection decision.

### Turn 3 — Socratic

The learner subsequently formed and tested an interpretation:

> "I think learning one small topic at a time might work because it makes the whole subject feel less complicated. Is that the main idea?"

**Selected style:** Socratic

The system briefly acknowledged the learner's interpretation and followed it with a focused reasoning question:

> "Which small topic would be the best starting point, and what makes you choose it?"

This was consistent with the intended Socratic behaviour because the learner was no longer primarily requesting emotional support or direct instructions, but was developing and checking their own understanding.

### Observed Adaptive Transition

The three consecutive turns produced the following transition within the same session:

**Low confidence / discouragement**  
→ **Supportive**

**Explicit request for structured guidance**  
→ **Directive**

**Developing and testing an understanding**  
→ **Socratic**

This test provides an implementation-level example of context-sensitive adaptation. The selected interaction style changed as the learner's expressed interaction need changed, rather than remaining fixed for the conversation or being determined only by isolated keywords.

This test should not be interpreted as evidence that the adaptive mechanism will always select the most appropriate style. Natural learner messages can be ambiguous, and more than one pedagogical interpretation may sometimes be reasonable. The final user evaluation is therefore used to investigate how learners experience the Manual and Adaptive interaction modes in practice.
---
## Relevance to the Thesis

This adaptive interaction mechanism is particularly relevant to the first research question:

> **RQ1. How can an LLM-based AI learning companion be designed to support meaningful learning interactions within an XR learning environment?**

It provides one design approach in which an LLM-based learning companion can dynamically vary its educational interaction behaviour according to conversational context rather than using one fixed tutoring style.

The evaluation of Manual and Adaptive interaction can also provide evidence about how learners experience this design and whether they prefer explicit control or context-sensitive adaptation.

The findings should therefore be considered together with participant questionnaire responses, qualitative feedback, teacher interviews, and observations from the prototype evaluation.
