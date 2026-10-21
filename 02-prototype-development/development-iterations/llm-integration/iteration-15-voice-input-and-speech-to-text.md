# Iteration 15 — Voice Input and Speech-to-Text Interaction

## Objective

The objective of this iteration was to extend the XR Learning Companion beyond text-based interaction by allowing learners to ask questions using their voice.

The goal was to introduce speech input while keeping the existing LLM and pedagogical interaction pipeline unchanged.

## Problem

The previous prototype primarily relied on typed questions.

In an immersive XR learning environment, requiring the learner to type every question can interrupt the interaction and make communication with the virtual learning companion less natural.

A voice-input pipeline was therefore needed that could:

- Capture speech from the headset microphone
- Convert the recorded audio into a suitable format
- Send the audio to the backend
- Transcribe the learner's speech
- Return the recognized text to the Unity application

## Implementation

A `VoiceManager` component was introduced in Unity to manage microphone-based input.

The voice interaction pipeline follows these steps:

1. The learner starts voice recording.
2. Audio is captured from the available headset microphone.
3. Recording is performed at 16 kHz with a maximum duration of 30 seconds.
4. The recorded audio is trimmed to the actual recorded sample length.
5. The audio is converted into WAV format.
6. The WAV data is sent to the backend `/transcribe` endpoint.
7. The backend processes the audio using speech-to-text.
8. The recognized transcript is returned to Unity.
9. The transcript is displayed in the existing question input field.

## Backend Speech-to-Text

A `/transcribe` endpoint was added to the backend.

The endpoint receives the recorded WAV file and sends it to the OpenAI `gpt-4o-mini-transcribe` model for speech recognition.

After transcription:

- The recognized text is returned to Unity.
- The temporary uploaded audio file is deleted from the backend.

This prevents temporary voice recordings from unnecessarily remaining on the server after transcription.

## Integration with the Existing System

Voice input was integrated into the existing conversation interface rather than creating a separate learning pipeline.

The speech transcript is placed in the same question input field used for typed interaction.

This allows voice input to continue through the existing:

- LLM conversation pipeline
- Manual interaction mode
- Adaptive interaction mode
- Supportive, Directive, and Socratic pedagogical styles

The introduction of speech input therefore extends the existing architecture instead of replacing it.

## Result

The complete speech-input pipeline was successfully implemented:

**Headset microphone → Audio recording → WAV conversion → Backend → Speech-to-text → Transcript returned to Unity**

The XR Learning Companion can now receive learner questions through spoken input in addition to the existing text-input foundation.

This established the technical basis for a multimodal Text and Voice interaction architecture.

## Next Iteration

The next iteration introduces explicit Text and Voice communication modes, including mode selection and switching between communication methods within the same research session.
