# Iteration 20 — Avatar Speaking Close-Up Interaction

## Objective

The objective of this iteration was to improve the spatial and conversational presentation of the embodied XR Learning Companion during spoken responses.

When the avatar begins speaking in Voice mode, the learner should receive a clearer face-to-face view of the virtual companion without permanently changing the normal learning environment.

## Problem

The avatar previously remained at the normal viewing distance while delivering spoken responses.

Although TTS and lip synchronization were already working, the speaking interaction could feel visually distant.

A closer speaking view was therefore explored to increase attention to the avatar's face and spoken presentation.

However, the solution needed to avoid:

- Moving the avatar away from its established position
- Permanently changing the learner's normal viewpoint
- Starting speech before the close-up movement was complete
- Introducing abrupt or uncomfortable camera transitions

## Early Approaches

Different approaches were explored before selecting the final implementation.

### Zoom / Field-of-View Approach

A camera zoom approach was tested as a possible way to create a closer view of the avatar.

This did not provide the desired spatial interaction and was not retained as the final solution.

### Avatar Proximity Approach

Moving the avatar closer to the learner was also explored.

This approach was rejected because the avatar should remain in its established position within the learning environment.

Moving the virtual companion itself changed the intended spatial relationship between the learner, avatar, and interface.

## Final Design Decision

The final approach keeps the avatar stationary and temporarily moves the XR viewpoint to a predefined speaking close-up position.

A dedicated `AvatarCameraCloseupPoint` defines the target position for the speaking view.

The `AvatarSpeakingCamera` component manages movement between:

- The learner's normal XR rig position
- The avatar speaking close-up position

The movement is smoothly interpolated rather than applied as an immediate position change.

## Speech Coordination

An important refinement was to coordinate the camera movement with the start of avatar speech.

The final sequence is:

1. The LLM response is generated.
2. The response is converted into TTS audio.
3. The speaking close-up is prepared.
4. The XR viewpoint moves to the close-up position.
5. The movement reaches the speaking position.
6. The avatar audio begins playing.
7. The avatar remains in the speaking view while the audio is playing.
8. After speech finishes, the XR viewpoint returns to its original position.

This prevents the avatar from beginning its spoken response while the learner is still moving toward the close-up view.

## Integration with Existing Voice Interaction

The speaking close-up is connected to the existing Voice-mode TTS workflow.

The avatar itself remains stationary and continues using:

- Standing idle body state
- TTS voice output
- Audio-driven lip synchronization

The close-up therefore changes the learner's temporary viewpoint rather than changing the avatar's position or animation behaviour.

Text mode does not require this spoken-response presentation because avatar TTS is not played in Text mode.

## Final Close-Up Configuration

The final speaking close-up target was positioned at:

- **X:** 0
- **Y:** 1.9
- **Z:** 3.15
- **Rotation:** 0, 0, 0
- **Scale:** 1, 1, 1

This configuration was retained after testing the avatar framing in the headset.

## Result

The XR Learning Companion now provides a coordinated speaking close-up during Voice-mode avatar responses.

The final interaction follows:

**TTS prepared → Move to speaking view → Avatar speaks with lip-sync → Speech ends → Return to normal view**

The avatar remains spatially stable while the learner receives a closer view during spoken interaction.

This completes the current speaking-presentation implementation used in the pilot-tested prototype.

## Next Step

The next stage is evaluation rather than another completed software iteration.

Initial pilot user testing is documented separately as an evaluation milestone. Findings from that evaluation will inform the next development iteration, including the planned integration of task guidance directly inside the XR environment.
