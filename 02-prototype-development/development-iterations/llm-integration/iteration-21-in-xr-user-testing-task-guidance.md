# Iteration 21 — In-XR User Testing Task Guidance

## Objective

The objective of this iteration is to improve the user-testing workflow by presenting task guidance directly inside the XR environment.

This iteration is based on findings from the initial pilot user testing.

The goal is to reduce the need for participants to remove or lift the headset to read task instructions from an external laptop.

## Problem Identified During Pilot Testing

During the initial pilot evaluation, participants were able to use both Text and Voice interaction with the XR Learning Companion.

However, the testing tasks were presented on a laptop outside the headset.

This created a usability problem, particularly for longer tasks and Socratic discussion scenarios.

Participants sometimes needed to:

1. Read the task on the laptop.
2. Remember the scenario or question.
3. Return attention to the XR environment.
4. Reconstruct the task from memory.
5. Speak or type the question.

This interrupted the immersive interaction and introduced unnecessary memory demand.

The issue was particularly noticeable for Socratic tasks because grey-area dilemmas often require more contextual information than simple factual questions.

## Design Goal

The testing instructions should be available inside XR while keeping the existing conversation system unchanged.

The participant should be able to see the current testing task without leaving the immersive environment.

The task interface should remain simple and should not compete visually with the main Conversation Panel.

## Planned Task Panel

A separate task-guidance panel will be introduced beside the existing Conversation Panel.

The panel will display only the current task rather than the complete testing sheet.

The planned information includes:

- Task number
- Task category
- Short context or scenario
- Question or activity
- Required communication mode
- Required pedagogical style

Navigation controls will allow the participant or researcher to move between tasks using:

- Previous
- Next

An example task presentation is:

**TASK 3 — SOCRATIC DISCUSSION**

**Use:** Voice | Socratic

**Dilemma:**  
A company can improve its AI by collecting more user data, but this may reduce user privacy.

**Ask:**  
“Should the company collect more data?”

The participant can then continue the discussion naturally with the learning companion.

## Architectural Separation

The task-guidance system will remain independent from the existing conversational architecture.

It should not modify the current:

- LLM interaction pipeline
- Text communication workflow
- Voice recording and speech-to-text pipeline
- Transcript review workflow
- Text-to-speech system
- Avatar lip synchronization
- Avatar speaking close-up
- Manual or Adaptive interaction architecture
- Supportive, Directive, or Socratic response logic
- Research database structure

Its purpose is to provide testing instructions inside the XR environment rather than change how the learning companion generates or delivers responses.

## Planned Implementation

The task-guidance interface will be implemented as a small independent XR UI panel.

A dedicated task-management component will control:

- The list of testing tasks
- The currently displayed task
- Previous-task navigation
- Next-task navigation
- Task text shown to the participant

The implementation will reuse the existing XR UI interaction setup where possible.

No changes to the working Voice or LLM pipeline are planned for this iteration unless a separate reproducible issue is identified.

## Expected Outcome

Participants should be able to complete the predefined testing activities while remaining inside the headset.

The intended workflow is:

**Read current task in XR → Interact with learning companion → Continue discussion → Move to next task**

This should reduce interruptions caused by external task sheets and make the evaluation procedure more consistent across participants.

## Evaluation Basis

This iteration directly responds to the strongest actionable usability finding from the initial pilot evaluation.

After implementation, the updated task workflow can be checked in the headset before continuing with further student and teacher evaluation.

## Supervisor Feedback Before Implementation

Before implementing the task-guidance interface, the proposed design and the findings from the initial pilot were discussed with the supervisor.

The discussion supported providing testing guidance inside the XR environment, particularly because participants had experienced difficulty referring to external task instructions while wearing the headset.

The supervisor also highlighted several additional considerations for the next evaluation:

- Participants should not only repeat predefined questions.
- The testing procedure should also allow participants to formulate and ask their own questions.
- Simple and personally relatable questions can be used to help participants become familiar with Voice interaction before more structured tasks.
- Testing questions should be appropriate for the participant group. Highly technical or abstract scenarios may be difficult for participants without a relevant background.
- Controller use should be explained clearly before the main testing tasks.
- A simple visual controller instruction guide should be considered because unfamiliarity with the XR controllers was observed during the pilot.
- Future evaluation should include explicit feedback about the avatar's appearance, facial movement, and whether the embodied companion feels natural or uncanny.

The supervisor also responded positively to the current speaking close-up interaction, where the learner's viewpoint moves toward the avatar rather than the avatar moving toward the learner.

Based on this feedback, the next implementation will continue with the in-XR task-guidance concept while also considering participant onboarding and opportunities for participant-generated questions.
