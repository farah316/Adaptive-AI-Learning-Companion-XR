# Iteration 17 — Spoken Avatar Response with Style-Aware TTS

## Objective

The objective of this iteration was to extend Voice mode from speech input into a two-way spoken interaction.

After the learner's spoken question is transcribed and processed by the LLM, the virtual learning companion should be able to deliver the generated response through speech as well as displaying it as text.

The spoken delivery should also reflect the active pedagogical interaction style.

## Problem

The previous voice implementation allowed the learner to speak to the system, but a complete voice-based interaction required spoken output from the learning companion.

Simply converting every response into speech was not sufficient because the system already supported different pedagogical styles:

- Supportive
- Directive
- Socratic

The vocal delivery should therefore remain consistent with the pedagogical behaviour of the generated response.

## Implementation

A text-to-speech pipeline was integrated into the existing Voice interaction workflow.

The resulting Voice-mode pipeline became:

1. Learner speaks
2. Speech is transcribed into text
3. The question is processed through the existing LLM pipeline
4. The active pedagogical style is applied
5. The generated answer is displayed as text
6. The answer is sent to the backend text-to-speech endpoint
7. Speech audio is generated
8. The audio is returned to Unity
9. The virtual learning companion plays the spoken response

The backend `/tts` endpoint uses the OpenAI `gpt-4o-mini-tts` model with the `marin` voice.

## Style-Aware Vocal Delivery

Different speech instructions were introduced according to the active pedagogical style.

### Supportive

Supportive responses use a warm, gentle, patient, and encouraging delivery.

The intention is to make assistance feel reassuring when the learner appears confused or needs additional support.

### Directive

Directive responses use a clear, confident, structured, and concise delivery.

The intention is to support explanations and direct instructional guidance.

### Socratic

Socratic responses use a thoughtful, curious, and questioning delivery.

The intention is to support reflective dialogue rather than making Socratic responses sound like direct instructions.

### Default / Adaptive Behaviour

When a specific style is not explicitly supplied, a natural and friendly tutor-like delivery is used.

In Adaptive interaction, the selected pedagogical style can therefore influence both the generated response and its spoken presentation.

## Text and Voice Behaviour

Text and Voice modes intentionally produce different output behaviour.

### Text Mode

**Text input → LLM response → Text output**

No avatar TTS audio is played.

### Voice Mode

**Speech input → Transcription → LLM response → Text output + Spoken avatar response**

This keeps the generated textual answer visible while also supporting spoken interaction with the embodied learning companion.

## Integration with the Existing Architecture

TTS was integrated into the existing conversation system rather than creating a separate response pipeline.

The same generated LLM response is used for both:

- The visible conversation response
- The avatar's spoken response

This helps keep the textual and spoken outputs consistent.

## Result

The Voice communication mode became a two-way spoken interaction.

The learner can speak to the XR Learning Companion and receive a spoken response from the virtual avatar while the response remains visible as text.

The active pedagogical style also influences how the response is spoken, connecting the existing Supportive, Directive, and Socratic interaction design with the embodied voice presentation.

## Next Iteration

The next iteration focuses on connecting the spoken response to the avatar's visible mouth movement and refining the avatar's behaviour while speaking.
