# Iteration 23 — TTS Reliability and Outdated Response Handling

## Overview

This iteration focused on improving the reliability of the avatar's spoken responses.

The existing Text-to-Speech pipeline was already capable of converting AI-generated responses into speech and playing the resulting audio through the virtual tutor.

The avatar speaking workflow also already included:

- Style-aware TTS generation
- Avatar audio playback
- Lip synchronization
- Speaking close-up behaviour
- Automatic return from the close-up after speech

However, repeated Voice interaction revealed an asynchronous reliability problem involving delayed TTS requests.

This iteration introduced request-version tracking and controlled retry behaviour without redesigning the existing TTS or avatar architecture.


## Observed Problem

During testing, the following behaviour was observed:

1. The participant asked a question.
2. The LLM successfully returned a text response.
3. In some cases, the avatar did not immediately speak the response.
4. The participant continued interacting with the system.
5. A delayed audio response from an earlier TTS request could later arrive.
6. The older response could then begin playing during a newer interaction.

This created a mismatch between the currently displayed conversation and the avatar's spoken response.

The problem was therefore not necessarily related to LLM response generation.

The text response could already be available correctly while the asynchronous TTS request was still delayed or had failed.


## Design Goal

The TTS workflow was refined with two reliability goals:

1. Prevent an outdated TTS response from being used after a newer response has become current.
2. Allow the current TTS request one automatic retry if the request fails.

The implementation was intentionally kept small so that the existing:

- LLM workflow
- STT workflow
- Database logging
- Avatar AudioSource
- Lip synchronization
- Avatar speaking camera

could remain unchanged.


## TTS Request Version Tracking

A request-version counter was added to `LLMManager.cs`:

```csharp id="df0zpb"
private int ttsRequestVersion = 0;
```

The version number represents the currently valid TTS response.


## Creating a New TTS Version

After a successful LLM response is received and processed, the TTS version is incremented before starting the speech request.

```csharp id="65e7pa"
ttsRequestVersion++;

StartCoroutine(
    SpeakWithTTS(
        response.answer,
        response.interactionStyle,
        ttsRequestVersion
    )
);
```

The current version is therefore passed into the TTS coroutine together with:

- Response text
- Interaction style

This allows the coroutine to determine later whether its result still belongs to the current response.


## Updated TTS Coroutine

The TTS coroutine was extended to receive both a request version and retry count.

```csharp id="dhr86p"
private IEnumerator SpeakWithTTS(
    string text,
    string interactionStyle,
    int requestVersion,
    int retryCount = 0
)
```

The default retry count is zero.

This allows the same coroutine to retry the current request without introducing a separate TTS implementation.


## Communication-Mode Protection

The existing behaviour that prevents avatar speech outside Voice mode was preserved.

```csharp id="78rthk"
if (sessionManager.InteractionInputMode != "voice")
{
    yield break;
}
```

Therefore, Text interaction continues to display the tutor's answer without triggering avatar TTS playback.


## Outdated TTS Response Detection

The TTS request is sent asynchronously to the backend.

After the request completes:

```csharp id="u1xw5v"
yield return request.SendWebRequest();
```

the request version is compared with the current global TTS version.

```csharp id="l4o26e"
if (requestVersion != ttsRequestVersion)
{
    Debug.Log(
        "Ignoring outdated TTS response."
    );

    yield break;
}
```

If the versions do not match, the completed TTS request belongs to an older response.

The audio is therefore ignored rather than being played.


## Why Version Checking Was Added

Without request-version checking, an older network request could complete after a newer interaction had already produced another response.

Because asynchronous requests do not necessarily complete in the same order in which they were started, request completion alone cannot guarantee that the audio still represents the most current response.

The version check provides a lightweight mechanism for rejecting TTS results that are no longer current.


## Normal TTS Playback

If the request succeeds and remains current, the returned MP3 audio is converted into an AudioClip and assigned to the existing avatar AudioSource.

```csharp id="3kvttn"
AudioClip clip =
    DownloadHandlerAudioClip.GetContent(request);

avatarAudioSource.clip = clip;
```

Before playback, the existing avatar speaking-camera workflow is prepared:

```csharp id="nl1vrg"
if (avatarSpeakingCamera != null)
{
    yield return StartCoroutine(
        avatarSpeakingCamera.PrepareForSpeech()
    );
}
```

The avatar audio then begins:

```csharp id="4s6flf"
avatarAudioSource.Play();

Debug.Log(
    "Avatar TTS audio playing."
);
```

The coroutine waits while the audio is playing:

```csharp id="2eyvaz"
yield return new WaitWhile(
    () => avatarAudioSource.isPlaying
);
```

The existing lip-sync and close-up presentation therefore continue to operate using the same audio playback architecture as before.


## Automatic Retry for the Current Response

A second reliability improvement was introduced for failed TTS requests.

If the TTS request fails, the error is logged:

```csharp id="k00xqo"
Debug.LogError(
    "TTS request failed: " +
    request.error
);
```

The system then checks two conditions:

- The request has not already been retried.
- The request still belongs to the current TTS version.

```csharp id="70u9hm"
if (
    retryCount < 1 &&
    requestVersion == ttsRequestVersion
)
```

If both conditions are satisfied, the system waits briefly:

```csharp id="ap2fgg"
yield return new WaitForSeconds(0.5f);
```

and retries the same TTS response:

```csharp id="wtnytq"
yield return StartCoroutine(
    SpeakWithTTS(
        text,
        interactionStyle,
        requestVersion,
        retryCount + 1
    )
);
```

This gives a temporary TTS failure one additional opportunity to recover.


## Retry Limits

The retry mechanism intentionally allows only one retry.

The sequence is therefore:

**Initial TTS request**

↓

**Success → Play current response**

or

**Failure → Wait 0.5 seconds**

↓

**Retry once**

↓

**Success → Play current response**

or

**Failure → Stop**

This prevents an infinite retry loop if the backend or network remains unavailable.


## Outdated Requests Are Not Retried

The version condition is also applied to retry behaviour.

An older failed request is not retried if a newer TTS response has already become current.

This prevents unnecessary network requests and reduces the possibility of old conversational responses interfering with the current interaction.


## Interaction with Avatar Speaking Close-Up

No redesign of the avatar speaking close-up was introduced in this iteration.

The existing sequence remains:

**Receive current TTS audio → Prepare avatar speaking close-up → Play avatar speech → Wait for playback → Return through the existing camera workflow**

A possible additional version check immediately before `AudioSource.Play()` was considered.

However, during the speaking close-up, the participant does not normally have practical access to the Conversation Panel for starting another conversational request.

For this prototype and evaluation workflow, an additional playback-stage version check was therefore not introduced.


## Preservation of Existing Systems

The reliability changes were deliberately isolated to the TTS request lifecycle.

The iteration did not modify:

- Speech-to-text transcription
- Voice recording
- Transcript review
- Question submission
- LLM prompting
- Supportive tutoring behaviour
- Directive tutoring behaviour
- Socratic tutoring behaviour
- Manual tutoring mode
- Adaptive tutoring mode
- Database logging
- Avatar lip synchronization
- Avatar animation baseline
- Avatar speaking close-up implementation
- Participant or chat identifiers

This allowed the reliability improvement to be introduced without restructuring the working interaction pipeline.


## Resulting Voice Response Pipeline

The updated Voice response sequence is:

**Participant sends reviewed question**

↓

**Backend generates LLM response**

↓

**Response text appears in the Conversation Panel**

↓

**TTS request version increases**

↓

**Current response is sent to TTS**

↓

**TTS request completes**

↓

**Version still current?**

**No → Ignore outdated response**

**Yes → Continue**

↓

**TTS successful?**

**Yes → Prepare close-up → Play speech**

**No → Retry current request once**

↓

**If retry succeeds → Play speech**

**If retry fails → Stop retrying**


## Validation Status

The version-tracking and retry logic was implemented successfully in `LLMManager.cs`.

The implementation provides explicit Console messages for important states, including:

- Outdated TTS responses
- TTS request failures
- Retry attempts
- Successful avatar audio playback

Repeated Voice interactions on Meta Quest are used to validate whether each successful LLM text response is followed by the expected current avatar speech.

If a text response appears without corresponding speech, the Unity Console logs can be used to distinguish between:

- TTS request failure
- Retry failure
- Outdated-response rejection
- Audio playback behaviour

This preserves a clear debugging path without changing unrelated systems.


## Known Concurrency Consideration

The TTS version currently increments when a successful new LLM answer is received.

It does not increment immediately when the participant submits a new question.

Therefore, there is a theoretical interval in which an earlier TTS request may still be considered current while a newer LLM request is waiting for its answer.

This behaviour was not redesigned in this iteration because the current avatar close-up interaction limits simultaneous participant interaction and the implemented version handling addressed the observed delayed-response problem.

Further request-level cancellation or conversation-turn identifiers could be considered if future testing demonstrates that more extensive concurrency control is necessary.


## Result

The TTS pipeline now includes explicit protection against outdated completed requests and a controlled recovery mechanism for temporary request failures.

The main improvements are:

- TTS responses are associated with a version.
- Older completed TTS responses can be rejected.
- The current failed TTS response can retry once.
- Outdated requests are not retried.
- Infinite retry behaviour is prevented.
- Existing avatar speech, lip-sync, and camera behaviour are preserved.

The change improves the reliability of spoken tutor responses without redesigning the established XR conversation architecture.


## Next Step

With the main prototype interaction flow, in-XR task guidance, Voice recording interface, and TTS reliability mechanisms implemented, development moves toward the final user evaluation.

The next stage focuses on preparing the evaluation instrument and collecting structured feedback on:

- XR usability
- Text and Voice interaction
- Supportive, Directive, and Socratic tutoring personalities
- Manual and Adaptive tutoring modes
- Avatar communication and appearance
- In-XR task guidance
- Overall learning experience
- Teacher perspectives on educational use, HCI, and data security
