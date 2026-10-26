# Iteration 24 — Supportive Interaction Style Refinement

## Objective

Refine the Supportive interaction style so that its conversational behaviour is more clearly distinguishable from the Directive interaction style.

## Motivation

During continued prototype testing, the Supportive and Directive styles could sometimes produce responses with a similar interaction pattern.

Although the Supportive prompt already used warm and encouraging language, some responses still moved relatively quickly from acknowledging the learner's difficulty to providing a solution or next step. This could make the interaction feel like a softer version of Directive guidance rather than a distinctly supportive educational interaction.

The goal of this refinement was therefore not to change the overall three-style design, but to strengthen the intended characteristics of the Supportive style.

## Refinement

The Supportive prompt was refined to place greater emphasis on:

- warm and natural acknowledgement of learner difficulty
- gentle reassurance when there is evidence that reassurance is appropriate
- reducing pressure when the learner feels overwhelmed or lacks confidence
- collaborative language rather than commanding language
- one manageable explanation or next step at a time
- learner choice in how the interaction continues
- acknowledgement of useful effort or developing understanding
- gentle and non-judgmental correction of misconceptions
- specific acknowledgement of progress rather than generic praise

The refinement also preserves the existing requirement that supportive language should not be added automatically when the learner does not show a need for it.

## Intended Distinction

The intended behavioural distinction can be summarized as follows:

**Supportive:**  
Acknowledge the learner's difficulty or effort, preserve confidence, reduce pressure, and help the learner continue through manageable and collaborative support.

**Directive:**  
Provide clear, structured, explicit, and actionable guidance when the learner needs instructions, steps, or a direct explanation.

The Supportive style should therefore not simply behave as Directive interaction with warmer wording.

## Behaviour Check

A manual test was conducted using a learner message that expressed repeated confusion and low confidence.

The refined Supportive response:

- acknowledged the learner's difficulty
- used collaborative language
- reduced the problem to a manageable idea
- avoided overwhelming the learner with multiple instructions
- offered the learner a choice about how to continue

A comparison with the Directive style using the same learner message produced a different response pattern, indicating a clearer behavioural distinction between the two interaction styles.

## Adaptive Mode Compatibility

The Supportive refinement changes how the tutor responds after Supportive has been selected. It does not change the Adaptive style-selection mechanism itself.

Adaptive mode continues to determine the learner's current interaction need and select between Supportive, Directive, and Socratic interaction.

Additional testing confirmed that the Adaptive mode could transition within the same conversation from:

**Supportive → Directive → Socratic**

as the learner's expressed interaction need changed.

The rationale and example for this adaptive behaviour are documented separately in `adaptive-interaction-design-rationale.md`.

## Result

The Supportive interaction style now provides a warmer, more collaborative, and learner-sensitive response pattern while remaining educationally focused and concise enough for the XR conversation interface.

The refined implementation is preserved in the prompt-engineering code snapshots as:

`prompt-06-supportive-prompt-final-refinement.js`
