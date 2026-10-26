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
## Implementation

Following the supervisor discussion and pilot findings, the task-guidance interface was implemented directly inside the XR environment.

The implementation was designed as a separate interface rather than extending the existing Conversation Panel. This allowed the task guidance to remain visible and independently positioned while preserving the existing conversational architecture.

The final task-guidance system consists of a separate root object:

`TaskPanelRoot_New`

This object exists at the root level of the scene rather than as a child of the Conversation Panel.

The task interface uses a World Space canvas and contains the task information, navigation controls, and a dedicated grab area.

The implemented structure includes:

- `TaskPanelRoot_New`
- `TaskCanvas`
- `TaskGuidancePanel`
- `TaskGrabHeader_New`
- Box Collider
- XR Grab Interactable
- Rigidbody
- Distance-based panel scaling

The original task-guidance interface that had been placed inside the Conversation Panel was disabled rather than deleted.

This preserved the previous implementation while allowing the final independent task panel to be tested safely.


## Independent XR Panel Interaction

An important refinement was making the task panel independently movable inside XR.

The panel uses its own XR Grab Interactable and a dedicated grab header:

`TaskGrabHeader_New`

A Box Collider was attached to the grab area so that the participant can grab and reposition the task panel without moving the Conversation Panel.

The XR Grab Interactable uses Kinematic movement and the same smooth movement behaviour already used successfully by the Conversation Panel.

This resulted in two independently movable interfaces:

- Conversation Panel
- Task Guidance Panel

The participant can therefore position the task instructions where they are comfortable while keeping the main conversation interface separate.

The independent grab behaviour was tested successfully on Meta Quest.


## Task Panel Visibility and Session Integration

The task panel was integrated into the existing session workflow through `SessionManager.cs`.

A separate GameObject reference was added:

```csharp
public GameObject taskPanel;
```

The `TaskPanelRoot_New` object was assigned to this reference in the Unity Inspector.

The panel is disabled before a communication mode has been confirmed.


### Starting a Session

When a new research session starts, the participant first sees the communication-mode selection interface.

The task panel remains hidden at this stage.

```csharp
sessionSetupPanel.SetActive(false);
modeSelectionPanel.SetActive(true);
conversationPanel.SetActive(false);
taskPanel.SetActive(false);
```


### Confirming the Communication Mode

After the participant selects Text or Voice and confirms the communication mode, both the Conversation Panel and Task Guidance Panel become available.

```csharp
modeSelectionPanel.SetActive(false);
conversationPanel.SetActive(true);
taskPanel.SetActive(true);
```

This ensures that task guidance appears only when the participant is ready to begin interacting with the learning companion.


### Switching Communication Mode

The prototype already allows participants to switch between Text and Voice without ending the research session.

When the participant opens the communication-mode selection interface again, both the Conversation Panel and Task Guidance Panel are temporarily hidden.

```csharp
conversationPanel.SetActive(false);
taskPanel.SetActive(false);
modeSelectionPanel.SetActive(true);
```

After the new communication mode is confirmed, both panels become visible again.

This preserves the existing participant ID, chat ID, and research session while keeping the interface state consistent.


### Ending the Session

When the session ends, the task panel is hidden together with the Conversation Panel.

```csharp
conversationPanel.SetActive(false);
taskPanel.SetActive(false);
```

The task-guidance interface therefore follows the same high-level session lifecycle as the main conversation interface without modifying the underlying LLM, STT, TTS, or database architecture.


## Final Task Design

The task guidance was expanded beyond the initial structured-task concept following supervisor feedback.

The final design explicitly tells participants that:

- They can ask the AI tutor any question they want.
- They should try the Supportive, Directive, and Socratic personalities.
- They should notice whether the personalities respond differently.
- The provided tasks are suggestions rather than mandatory scripts.
- They can ignore the suggested tasks and formulate their own questions.
- There are no right or wrong questions.

This was intended to reduce the risk that the evaluation would only measure participants' ability to repeat predefined prompts.


## Introductory Guidance

Before the numbered tasks, the task panel presents an introductory page explaining how the participant can use the system.

The introduction encourages participants to explore all three tutoring personalities and explains that feedback about the differences between these personalities will be collected after the session.

The participant then uses the `Next` control to begin the suggested activities.


## Final Testing Activities

Eight suggested activities were included in the final task-guidance interface.

### Task 1 — General Conversation

**Communication:** Text  
**Style:** Participant choice

The participant discusses a hobby or free-time interest and can ask the tutor for advice, ideas, or suggestions for improvement.

This provides a simple introduction to interacting with the tutor.


### Task 2 — Everyday Decision

**Communication:** Voice  
**Style:** Participant choice

The participant discusses an everyday decision involving studies, time, activities, or alternative choices.

This introduces Voice interaction using a familiar and personally relatable topic.


### Task 3 — Supportive Interaction

**Communication:** Text  
**Style:** Supportive

The participant discusses something difficult, confusing, or stressful in studies or everyday life.

The task is intended to expose the participant to the supportive tutoring behaviour.


### Task 4 — Directive Interaction

**Communication:** Voice  
**Style:** Directive

The participant discusses the use of AI tools for studying, including possible benefits and concerns such as accuracy or dependence.

The task provides an opportunity to experience clearer and more direct guidance.


### Task 5 — Socratic Interaction

**Communication:** Voice  
**Style:** Socratic

The participant considers a scenario involving university use of AI monitoring of students' learning activities.

The scenario introduces a trade-off between possible educational support and student privacy.

The participant can discuss what the university should do while experiencing the questioning and reflective behaviour of the Socratic personality.


### Task 6 — Would You Rather?

**Communication:** Voice  
**Style:** Participant choice

The participant asks the tutor to provide an interesting "Would You Rather?" question.

After choosing an option, the participant can ask the tutor to challenge the choice or present another perspective.

This task supports a more conversational and playful interaction while still encouraging explanation and reflection.


### Task 7 — Imagine the Future

**Communication:** Text  
**Style:** Participant choice

The participant imagines visiting the world approximately 50 years in the future.

Possible discussion topics include technology, education, employment, transport, entertainment, and everyday life.

The participant and tutor can compare ideas about how the future may differ from the present.


### Task 8 — Create Something Together

**Communication:** Voice  
**Style:** Participant choice

The participant collaborates with the AI tutor to invent something new.

Possible ideas include an application, device, game, robot, or new learning method.

The tutor can ask questions while the participant contributes ideas and develops the concept step by step.


## Navigation

The task panel provides:

- `Previous`
- `Next`

Only the current task is displayed.

This avoids presenting the participant with a long external testing sheet and reduces the amount of information that needs to be remembered while wearing the headset.

Participants can move forward or backward through the task sequence as required.


## Preservation of Existing Systems

The implementation intentionally avoided changes to the working conversational systems.

The task-guidance implementation did not alter:

- LLM response generation
- Manual or Adaptive tutoring logic
- Supportive, Directive, or Socratic prompting
- Text interaction
- Voice recording
- Speech-to-text transcription
- Transcript review and correction
- Text-to-speech
- Avatar lip synchronization
- Avatar speaking close-up
- Participant and chat identifiers
- Research database logging

The task panel therefore acts as an evaluation-support interface rather than a new component of the AI response pipeline.


## Headset Validation

The completed implementation was tested on Meta Quest.

The following behaviour was confirmed:

1. The task panel remains hidden during Session Setup.
2. The task panel remains hidden during communication-mode selection.
3. The task panel appears after Text or Voice mode is confirmed.
4. The Conversation Panel and Task Guidance Panel can be moved independently.
5. Previous and Next navigation works through the task sequence.
6. The participant can move from the introductory guidance through the numbered tasks.
7. Switching communication mode temporarily hides the task panel.
8. Confirming the new communication mode restores the task panel.
9. Ending the session hides the task panel.
10. The existing conversation, Voice, avatar, and database systems continue to operate independently from the task guidance.


## Result

The task-guidance concept identified after the pilot evaluation was successfully integrated into the XR prototype.

The final workflow is:

**Start session → Select Text or Voice → View task guidance inside XR → Interact with the AI tutor → Navigate between optional tasks → Switch communication mode when required → Continue the same research session**

Participants are no longer dependent on an external laptop to read the suggested testing activities.

At the same time, the final design does not restrict participants to predefined prompts. The task panel provides guidance while preserving the freedom to formulate personal or spontaneous questions.

This completes the in-XR task-guidance implementation used for the next stage of user evaluation.


## Next Step

Following completion of the in-XR task-guidance workflow, development continued with refinements to the Voice interaction.

The next iteration focuses on making the recording state clearer to the participant by replacing the previous recording interaction with an explicit **Mic → Stop** workflow.
