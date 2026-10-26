# Iteration 22 — Voice Recording Interaction Refinement

## Overview

This iteration refined the Voice interaction workflow of the XR Learning Companion.

The existing speech-to-text pipeline was already functional. Participants could start recording, speak to the tutor, stop recording, and receive a transcription through the backend STT service.

However, the recording state was not sufficiently clear from the interface. The same voice interaction control was being used to manage the recording process, which could make it less obvious whether the system was currently listening or waiting for the participant to begin speaking.

The goal of this iteration was therefore to improve the interaction feedback without changing the existing speech-to-text, LLM, database, or avatar systems.


## Problem

The Voice communication mode required a clearer distinction between two states:

1. Ready to begin recording
2. Currently recording and ready to stop

For user evaluation, participants should be able to understand these states directly from the interface without relying on additional explanation.

A conventional **Microphone → Stop** interaction was selected because it provides a clearer visual indication of the current recording state.


## Design Decision

The existing microphone button was retained as the control for starting voice recording.

A second button was created for stopping the recording:

`StopVoiceButton`

The final interaction became:

**Mic → Recording → Stop → Speech-to-Text → Transcript Review → Send**

The Stop button uses a square stop symbol rather than another microphone symbol.

Only one of the two controls is visible at a time:

- Before recording: `VoiceButton` visible
- During recording: `StopVoiceButton` visible
- After stopping: `VoiceButton` visible again

This provides immediate visual feedback about whether the microphone is currently recording.


## Unity UI Implementation

The existing `VoiceButton` was duplicated to create:

`StopVoiceButton`

The duplicated control retained the same general positioning and interaction behaviour so that the recording controls would not move unexpectedly when the state changed.

The icon was replaced with a square stop symbol.

The Stop button remained connected to:

`VoiceManager.ToggleRecording()`

The initial interface state was configured as:

- `VoiceButton` — Active
- `StopVoiceButton` — Inactive

This means the participant initially sees the microphone control and only sees the Stop control after recording begins.


## VoiceManager Integration

Two GameObject references are used by `VoiceManager.cs` to control the recording-state interface:

```csharp id="8gx2rm"
public GameObject voiceButton;
public GameObject stopVoiceButton;
```

The existing recording state continues to be tracked using:

```csharp id="ex5z4q"
private bool isRecording = false;
```

The microphone device is also stored:

```csharp id="95vr6d"
private string microphoneName;
```


## Starting Voice Recording

When recording begins, the first available microphone is selected and recording starts at 16 kHz.

```csharp id="1qx5nk"
microphoneName = Microphone.devices[0];

recordedClip = Microphone.Start(
    microphoneName,
    false,
    30,
    16000
);

isRecording = true;

voiceButton.SetActive(false);
stopVoiceButton.SetActive(true);

Debug.Log("Voice recording started.");
```

The interface therefore changes immediately from the microphone button to the Stop button.

The participant can visually identify that recording is active.


## Stopping Voice Recording

When the participant presses Stop, the current microphone position is captured before ending the recording.

```csharp id="sk4b4d"
int recordedSamples =
    Microphone.GetPosition(microphoneName);

Microphone.End(microphoneName);

isRecording = false;

stopVoiceButton.SetActive(false);
voiceButton.SetActive(true);
```

The UI immediately returns to its normal microphone state.

The recorded sample count is then checked before audio processing continues.

```csharp id="lyh2pp"
if (recordedClip == null || recordedSamples <= 0)
{
    Debug.LogError(
        "No voice audio was recorded."
    );

    return;
}
```

This prevents an empty recording from being sent to the transcription service.


## Audio Trimming

The original microphone AudioClip can contain unused audio because the recording buffer supports a longer maximum recording duration.

After recording stops, the captured sample position is therefore used to create a trimmed AudioClip containing only the recorded portion.

```csharp id="i58xrt"
AudioClip trimmedClip =
    TrimAudioClip(
        recordedClip,
        recordedSamples
    );
```

The trimmed recording is then converted into WAV data:

```csharp id="40mdxm"
byte[] wavData =
    ConvertAudioClipToWav(trimmedClip);
```

The resulting audio is sent to the existing speech-to-text workflow.

```csharp id="wyuy70"
StartCoroutine(
    SendAudioForTranscription(wavData)
);
```


## Speech-to-Text Workflow

The existing transcription architecture was preserved.

The recorded WAV audio is sent to the backend `/transcribe` endpoint.

The backend processes the recording using the configured speech-to-text model and returns the recognised text to Unity.

No automatic LLM request is triggered immediately after transcription.


## Transcript Review Before Sending

The recognised speech is placed into the existing question input field:

```csharp id="2i02bk"
llmManager.questionInput.text =
    response.text;
```

This preserves the transcript-review workflow introduced in the earlier development iterations.

The participant can therefore:

1. Speak a question.
2. Stop recording.
3. Read the recognised transcript.
4. Correct the transcript if necessary.
5. Press Send manually.

This gives the participant control over what is ultimately submitted to the AI tutor.


## Final Voice Interaction Flow

The completed Voice workflow is:

**Select Voice mode**

↓

**Press Mic**

↓

**Microphone recording begins**

↓

**Mic button changes to Stop**

↓

**Participant speaks**

↓

**Press Stop**

↓

**Recording ends**

↓

**Recorded audio is trimmed**

↓

**Audio is converted to WAV**

↓

**WAV is sent to the STT backend**

↓

**Transcript appears in the Question Input**

↓

**Participant reviews or edits the transcript**

↓

**Participant presses Send**

↓

**Question is sent to the LLM**

↓

**Tutor response appears**

↓

**Avatar presents the spoken response**


## Preservation of Existing Architecture

This iteration was intentionally limited to improving the recording interaction and recording-state feedback.

It did not redesign the existing:

- Speech-to-text backend
- Transcript review workflow
- LLM request architecture
- Manual tutoring mode
- Adaptive tutoring mode
- Supportive, Directive, or Socratic personalities
- Database logging
- Text-to-speech pipeline
- Avatar lip synchronization
- Avatar speaking close-up
- Session identifiers

This reduced the risk of introducing regressions into systems that were already working.


## Meta Quest Validation

The updated interaction was tested directly on Meta Quest.

The following behaviour was confirmed:

1. The microphone button is visible before recording.
2. Pressing the microphone button starts recording.
3. The microphone button disappears while recording.
4. The Stop button appears while recording.
5. Pressing Stop ends the recording.
6. The Stop button disappears.
7. The microphone button becomes visible again.
8. The recorded speech is sent for transcription.
9. The recognised transcript appears in the existing Question Input.
10. The participant can review or edit the transcript before sending it.
11. The existing LLM response workflow continues to operate.

The **Mic → Stop** interaction worked successfully during headset testing.


## Observed Reliability Consideration

During later testing, an intermittent Voice-input behaviour was observed.

In some cases, a voice recording appeared not to produce the expected transcription.

One possible point of investigation is the timing between:

`Microphone.Start()`

and the point at which valid microphone samples become available on the Quest device.

The current implementation sets the recording state immediately after calling `Microphone.Start()`.

If recording is stopped extremely quickly, `Microphone.GetPosition()` may return no samples or an insufficient amount of useful audio.

A behavioural test was therefore identified:

**Press Mic → allow the microphone to initialise → speak → briefly wait → press Stop**

This timing behaviour was treated as an observation for further validation rather than as a confirmed technical cause.


## Important Implementation Status

No additional minimum-recording-duration safeguard was added during this iteration.

An early safeguard concept was considered, but it was not integrated into the final implementation because microphone shutdown and state restoration must remain correctly ordered.

Therefore, the documented implementation reflects only the code that was actually introduced and validated.

Further microphone-startup protection should only be added if repeated headset testing demonstrates that it is necessary.


## Result

The Voice interaction now communicates the recording state more clearly.

Instead of relying on a single ambiguous recording control, the participant receives an explicit visual transition:

**Mic → Stop → Mic**

The underlying speech-to-text and transcript-review architecture remains unchanged.

This refinement improves the usability of Voice interaction while preserving the existing research-session and conversational systems.


## Next Step

Following the Voice interaction refinement, testing identified a separate reliability issue in the spoken avatar response.

In some cases, an earlier text-to-speech request could be delayed and later play during a newer interaction.

The next iteration therefore focuses on **TTS request reliability, outdated-response handling, and controlled retry behaviour**.
