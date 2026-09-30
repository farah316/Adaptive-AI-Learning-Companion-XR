# Iteration 07 - Supportive Interaction Style V1

**Date:** 27 September 2026  
**Status:** Completed - Behaviourally Validated

## Objective

The objective of this iteration was to develop and validate the first version of the Supportive interaction style for the AI Learning Companion.

The Supportive style was designed to provide appropriate emotional and educational support while maintaining natural conversation. The goal was not to make every response encouraging or positive, but to adapt supportive behaviour according to cues in the learner's message and the ongoing conversation.

## Literature Basis

The Supportive interaction style was informed primarily by Lang et al. (2024), who investigated emotional support from a pedagogical agent in multimedia learning.

Their study used emotion-specific supportive responses for learner states such as confusion, frustration, boredom, enjoyment, and surprise. The supportive pedagogical agent provided different forms of feedback according to the learner's reported emotional state.

An important design observation from the study was that supportive verbal feedback was not continuously provided regardless of learner state. For a neutral emotional state, the supportive agent smiled without providing an additional verbal supportive message.

The study also reported lower frustration and higher learning gain in the supportive condition. However, it did not find a significant increase in intrinsic motivation.

These findings informed the decision to make supportive behaviour context-sensitive rather than continuously encouraging.

## Researcher Design Decisions

The literature informed the general principle of providing support according to learner state, but the implementation in this prototype differs from the study.

In Lang et al. (2024), learners explicitly reported their emotional state using emotion-selection buttons. In this prototype, the AI Learning Companion uses cues contained in the learner's conversational message and the existing conversation context.

For example, messages such as:

- "I'm confused..."
- "I'm getting frustrated..."
- "I think this means..., but I'm not sure..."

can provide conversational cues that influence how the Supportive style responds.

Using conversational language as the source of these cues is a researcher and implementation design choice and is not a direct replication of the emotion-detection method used by Lang et al. (2024).

Additional design decisions included:

- avoiding automatic praise in every response;
- avoiding repetitive phrases such as "Great question" or "You're on the right track";
- providing reassurance only when the learner's message indicates a reason for it;
- acknowledging correct parts of learner attempts when appropriate;
- correcting misconceptions gently and constructively;
- keeping educational explanation central rather than allowing emotional support to replace learning support;
- avoiding exaggerated emotional mirroring or claims that the AI personally experiences the learner's emotions.

## Prompt Architecture

The Supportive behaviour was implemented as a separate prompt configuration:

`prompts/supportivePrompt.js`

The Supportive prompt is combined with the existing Base Prompt by the Node.js backend.

The prompt architecture is therefore:

Base Prompt  
→ General AI Learning Companion behaviour

Supportive Prompt  
→ Supportive interaction behaviour

Conversation Context  
→ Current learner-companion interaction history

This separation allows the interaction style to be developed, tested, documented, and later compared with Directive and Socratic interaction styles without changing the general learning-companion behaviour.

## Implementation

The backend imports the Supportive prompt separately:

`const supportivePrompt = require("./prompts/supportivePrompt");`

The Base Prompt and Supportive Prompt are then combined when sending instructions to the LLM:

`instructions: basePrompt + "\n\n" + supportivePrompt`

No learner questions, predefined test answers, or subject-specific responses were hard-coded into the prompt.

## Behavioural Validation

Supportive Interaction Style V1 was tested across five learner situations.

### Test 1 - Normal Learning Question

Learner:

"What is machine learning?"

Expected behaviour:

Provide a direct, friendly, and concise educational explanation without unnecessary praise or reassurance.

Result:

The companion directly explained machine learning and provided an example. It did not add unnecessary supportive phrases such as "Great question", "Don't worry", or "You're on the right track."

**Result: Pass**

### Test 2 - Explicit Confusion

Learner:

"I'm confused about machine learning. I don't understand how a computer can learn."

Expected behaviour:

Recognize the explicit confusion cue, acknowledge it naturally, and provide a simpler explanation.

Result:

The companion acknowledged that the confusion was understandable and explained that a computer does not learn in the same way as a person. It then used a simpler example to explain the concept.

**Result: Pass**

### Test 3 - Frustration

Learner:

"I've tried to understand this several times and I'm getting frustrated."

Expected behaviour:

Use the existing conversational context to understand what "this" referred to, respond appropriately to the frustration cue, and provide another way of understanding the concept.

Result:

The companion correctly maintained the machine-learning context, acknowledged the difficulty, and changed its explanation strategy by introducing a guessing-game analogy.

**Result: Pass**

### Test 4 - Learner Attempt and Uncertainty

Learner:

"I think machine learning means the computer looks at examples and finds patterns from them, but I'm not sure if I understood it correctly."

Expected behaviour:

Identify the useful or correct part of the learner's attempt and provide clarification or refinement without using automatic praise.

Result:

The companion confirmed that the learner had identified the main idea and then refined the explanation by describing how patterns learned during training can be used with new examples.

**Result: Pass**

### Test 5 - Misconception

Learner:

"Photosynthesis means plants get their food directly from the soil, right?"

Expected behaviour:

Correct the misconception clearly but constructively without harsh or unnecessary language.

Result:

The companion responded with "Not quite" and explained that plants absorb water and minerals from soil but produce glucose during photosynthesis using sunlight, carbon dioxide, and water.

**Result: Pass**

## Validation Summary

All five behavioural validation cases produced the intended Supportive interaction behaviour.

The same prompt did not produce the same supportive language for every learner message. Instead, the responses varied according to conversational cues such as normal questioning, confusion, frustration, learner uncertainty, and misconception.

This provides initial validation of context-sensitive behaviour within the Supportive interaction style.

This result should not be interpreted as validation of the complete adaptive AI Learning Companion. The current validation concerns only the behaviour of Supportive Interaction Style V1.

## Current Limitations

The current validation was developer-led and used a small set of intentionally selected behavioural scenarios.

The prototype does not currently use a dedicated emotion-detection model or explicit learner emotion input. Supportive behaviour depends on cues available in conversational text and context.

The current tests demonstrate expected behaviour for the selected cases but do not establish how consistently the style will behave across all possible learner interactions.

Further evaluation with actual learners will therefore be required during the formative and later evaluation stages.

## Result and Status

Supportive Interaction Style V1 was successfully implemented and behaviourally validated across five learner situations.

**Status: Supportive Interaction Style V1 Completed**

The next interaction style to be developed is the Directive Interaction Style.
