# Iteration 19 — Voice Transcript Review and Correction

## Objective

The objective of this iteration was to improve the reliability and usability of voice interaction by allowing learners to review the speech-to-text transcript before sending it to the learning companion.

This was particularly important for educational conversations where technical terms or domain-specific vocabulary may not always be transcribed correctly.

## Problem

In the earlier voice-input workflow, a spoken question could continue directly from speech recognition into the conversational pipeline.

Speech-to-text systems can occasionally misrecognize:

- Technical terminology
- Similar-sounding words
- Names or specialised vocabulary
- Speech affected by pronunciation or background noise

If an incorrect transcript is sent directly to the LLM, the generated response may address a question that the learner did not intend to ask.

For research-oriented user testing, it was therefore important to give the participant control over the recognized text before submission.

## Design Change

The voice workflow was changed so that speech recognition and question submission became two separate actions.

The updated workflow is:

1. The learner records a spoken question.
2. The audio is sent to the speech-to-text service.
3. The recognized transcript is returned to Unity.
4. The transcript is placed in the existing question input field.
5. The learner can read the recognized text.
6. The learner can correct the transcript if necessary.
7. The learner manually sends the final question.

The transcript is therefore no longer treated as an automatically submitted question.

## Integration with the Existing Interface

A separate transcript-review interface was not required.

Instead, the existing question input field is reused.

This keeps the interaction consistent between communication modes:

### Text Mode

The learner types or edits the question in the question input field and then sends it.

### Voice Mode

The learner speaks, receives the recognized transcript in the same question input field, reviews or edits it, and then sends it.

This allows both communication methods to converge on the same final question-submission workflow.

## Research and Usability Rationale

The change provides participants with greater control over what is actually submitted to the learning companion.

It also separates two potential sources of error:

- Speech recognition error
- LLM response behaviour

If the learner can verify the transcript before submission, an incorrect LLM response is less likely to be caused simply by unnoticed speech-recognition errors.

This is useful during user evaluation because the researcher can more clearly interpret whether an interaction issue originates from speech input or from the conversational system.

## Result

Voice interaction now follows a review-before-send workflow:

**Speak → Transcribe → Display transcript → Review/Edit → Send → LLM**

Learners can correct recognized speech before it becomes part of the conversation.

The change improves participant control while preserving the same conversation interface and LLM pipeline used by Text mode.

## Next Iteration

The next iteration focuses on the avatar's spatial presentation during spoken responses by introducing an automatic speaking close-up while keeping the avatar itself stationary.
