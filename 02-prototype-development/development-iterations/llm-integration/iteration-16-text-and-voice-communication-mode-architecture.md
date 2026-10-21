# Iteration 16 — Text and Voice Communication Mode Architecture

## Objective

The objective of this iteration was to integrate Text and Voice as two explicit communication modes within the same XR Learning Companion.

The system needed to allow participants to choose how they communicate with the learning companion without changing the existing pedagogical interaction architecture or creating separate research sessions.

## Problem

Voice input had been introduced in the previous iteration, but the prototype still needed a clear architecture for managing Text and Voice interaction.

The communication method needed to remain separate from the pedagogical interaction mode.

These represent two different dimensions of the system:

- **Communication mode:** Text or Voice
- **Interaction mode:** Manual or Adaptive
- **Pedagogical style:** Supportive, Directive, or Socratic

The system also needed to allow participants to switch between Text and Voice without creating a new participant or conversation session.

## Implementation

A communication-mode selection stage was added to the session flow.

The resulting interaction flow became:

1. Session Setup
2. Select Text or Voice
3. Continue to the Conversation Panel
4. Interact using the selected communication mode
5. Switch communication mode when needed
6. End the session when testing is complete

The selected communication method is represented internally as either:

- `Text`
- `Voice`

## Text Mode

In Text mode:

- The learner enters a question using the existing question input field.
- The question is sent through the existing LLM pipeline.
- The response is displayed as text.
- Avatar speech output is not played.

This preserves the original text-based interaction workflow.

## Voice Mode

In Voice mode:

- The voice interaction control becomes available.
- The learner can record a spoken question.
- Speech is transcribed into text.
- The question continues through the same LLM and pedagogical interaction pipeline.
- The response is displayed as text.
- Spoken avatar output can also be used as part of the Voice interaction workflow.

This avoids creating a separate conversational system specifically for voice.

## Same-Session Mode Switching

A mode-switching function was introduced so that participants can move between Text and Voice during an active session.

Switching communication mode does not create a new research session.

The existing:

- Participant ID
- Chat ID
- Conversation context

remain active.

This allows Text and Voice interactions to occur within the same participant session while preserving conversation continuity.

## Research Data Logging

The communication mode was added as a separate field in the research data.

Each recorded message can therefore preserve information about whether the interaction occurred through:

- Text
- Voice

This is stored independently from the interaction mode and pedagogical style.

The resulting data can distinguish between:

**Communication Mode → Text / Voice**

**Interaction Mode → Manual / Adaptive**

**Interaction Style → Supportive / Directive / Socratic**

This separation is important for later analysis because communication method and pedagogical behaviour represent different aspects of the XR learning experience.

## Result

The XR Learning Companion now supports Text and Voice as integrated communication methods within the same conversation architecture.

Participants can:

- Select Text or Voice before entering the conversation
- Use the same pedagogical interaction system in either communication mode
- Switch between Text and Voice without ending the session
- Maintain the same participant and conversation identifiers
- Store the communication mode alongside the research interaction data

This created the multimodal interaction architecture required for later comparative user testing.

## Next Iteration

The next iteration extends Voice mode by adding spoken avatar responses through text-to-speech, including vocal delivery adapted to the active pedagogical style.
