# Iteration 18 — Avatar Lip-Sync and Speech Presentation Refinement

## Objective

The objective of this iteration was to improve the embodied presentation of the XR Learning Companion during spoken responses.

After text-to-speech had been integrated, the avatar could produce spoken answers, but the visual presentation also needed to indicate that the virtual learning companion was actively speaking.

The main focus was therefore to connect the generated speech audio with visible mouth movement while maintaining stable and natural avatar behaviour.

## Problem

Playing speech audio from a visually static avatar reduced the sense that the response was being delivered by the embodied learning companion.

At the same time, adding large body or hand animations risked making the avatar appear unnatural or distracting.

The speaking behaviour therefore needed to balance:

- Visible speech feedback
- Natural avatar presentation
- Minimal unnecessary movement
- Stability during learner interaction

## Lip-Sync Implementation

An `AvatarLipSync` component was introduced to connect the avatar's mouth movement with the currently playing speech audio.

The system analyses the amplitude of the audio being played through the avatar's audio source.

The detected speech intensity is then used to control facial blend shapes.

The active mouth movements include:

- `jawOpen`
- `mouthFunnel`
- `mouthPucker`

The jaw movement provides the primary speaking motion, while smaller funnel and pucker values provide additional variation to the mouth shape.

The movement is smoothed to avoid abrupt changes between frames.

When speech stops, the mouth blend shapes return toward their neutral values.

## Audio-Driven Behaviour

The lip-sync implementation is driven by the actual TTS audio rather than by a predefined talking animation.

The resulting presentation follows this relationship:

**TTS audio plays → Audio amplitude is analysed → Mouth blend shapes respond → Avatar appears to speak**

This keeps the visible mouth movement connected to the generated spoken response.

## Body and Gesture Experimentation

Additional body and hand movements were also explored as a possible way to make the virtual tutor more expressive.

Different talking and gesture animation approaches were tested.

However, these movements did not appear natural enough in the current prototype and sometimes reduced the stability of the interaction.

For this reason, the experimental body and hand movements were not retained as part of the active speaking behaviour.

## Final Design Decision

The final speaking presentation for this iteration uses:

- Stable standing idle body state
- TTS voice output
- Audio-driven lip synchronization
- No additional active talking or hand-gesture animation

This keeps attention on the learning dialogue while still providing visible feedback that the embodied companion is speaking.

The decision also avoids retaining animation simply for visual complexity when it does not improve the perceived interaction quality.

## Result

The XR Learning Companion now provides synchronized visual mouth movement during spoken responses.

The avatar remains physically stable while its facial movement responds to the generated speech audio.

The iteration also established a deliberate design decision to prioritize stable and understandable embodied behaviour over additional body animation that appeared less natural during testing.

## Next Iteration

The next iteration improves the voice-input workflow by allowing the learner to review and correct the speech-to-text transcript before submitting the question to the learning companion.
