# Evaluation Milestone — Initial Pilot User Testing

## Objective

The objective of this pilot evaluation was to test the current XR Learning Companion with users before conducting the main study.

The pilot focused on whether participants could understand and use the current interaction flow and whether the Text and Voice communication modes were practical during an XR learning session.

The pilot was also used to identify usability problems that should be addressed before larger-scale evaluation.

## Prototype Evaluated

The pilot was conducted using the prototype developed through Iterations 14–20.

The tested system included:

- Participant and session setup
- Text and Voice communication modes
- Manual and Adaptive interaction modes
- Supportive, Directive, and Socratic pedagogical styles
- Speech-to-text input
- Transcript review before submission
- Text-to-speech avatar responses
- Avatar lip synchronization
- Avatar speaking close-up interaction
- Same-session switching between Text and Voice
- Research-session and interaction logging

## Pilot Procedure

Participants experienced the XR Learning Companion using a Meta Quest headset.

The testing activities required participants to interact with different parts of the system and experience both Text and Voice communication.

The tasks also included interaction scenarios designed for different pedagogical styles.

Examples included:

- Asking factual questions for Directive interaction
- Asking for help or clarification for Supportive interaction
- Discussing grey-area dilemmas for Socratic interaction
- Experiencing Adaptive interaction behaviour

After using the prototype, participants provided feedback about their experience.

## Feedback Collection

Pilot feedback was collected using a structured questionnaire.

The questionnaire included feedback related to:

- Ease of using the XR Learning Companion
- Preference between Text and Voice interaction
- Voice interaction and speech recognition
- Avatar interaction and naturalness
- Overall usability
- Suggested improvements

The pilot responses showed that participants were able to use both communication methods.

Preferences were not identical across participants.

Some participants preferred Voice interaction or considered Text and Voice similarly useful, while another participant preferred Text because typing felt easier.

This indicates that maintaining both communication methods is useful rather than assuming that one method is suitable for every learner.

## Voice Interaction Findings

Voice interaction was functional during the pilot and participants were able to communicate with the learning companion through speech.

However, participant feedback also identified speech recognition as an area that could be improved.

Comments included suggestions for:

- More accurate voice detection
- Improved voice recognition

During pilot observation, there were also occasional moments where voice interaction appeared inconsistent or the transcription did not match the expected language.

These behaviours were not consistently reproducible during later developer testing.

Therefore, they are treated as pilot observations and participant-reported usability concerns rather than confirmed persistent technical failures.

The transcript review and correction step remains useful because participants can verify recognized speech before sending the question to the LLM.

## Main Usability Problem Identified

The clearest usability problem was not the basic Text or Voice interaction itself.

The main problem was how the testing tasks were presented.

The task instructions were displayed on a laptop outside the XR headset.

For short tasks this was manageable, but longer predefined questions were difficult to use, particularly the grey-area dilemmas used for Socratic interaction.

Participants sometimes needed to:

1. Remove or lift the headset.
2. Read the task from the laptop.
3. Remember the question or scenario.
4. Return attention to the XR environment.
5. Reconstruct the question.
6. Speak or type it to the learning companion.

This interrupted the immersive interaction.

The problem became more noticeable when a task contained a longer scenario that participants needed to remember before speaking.

## Socratic Interaction Observation

The issue was especially relevant for Socratic tasks.

Socratic interaction was designed around grey-area dilemmas where there is not necessarily one simple correct answer.

These scenarios require enough context for the learner to understand the dilemma before discussing it with the learning companion.

When that context exists only outside the headset, the participant must remember too much information before beginning the XR discussion.

This creates unnecessary memory demand that is unrelated to the intended learning interaction.

## Design Implication

The pilot indicates that task guidance should be moved into the XR environment.

Instead of presenting the entire testing sheet inside XR, a small independent task panel can present only the current task.

A future task panel could display:

- Task number
- Short context
- Current question or activity
- Required communication mode
- Required pedagogical style
- Previous task control
- Next task control

For example:

**TASK 3 — SOCRATIC DISCUSSION**

**Use:** Voice | Socratic

**Dilemma:**  
A company can improve its AI by collecting more user data, but this may reduce user privacy.

**Ask:**  
“Should the company collect more data?”

The participant can then continue the Socratic discussion naturally with the learning companion without repeatedly referring to an external laptop.

## Why the Task Panel Should Remain Independent

The proposed task-guidance interface should remain separate from the conversational architecture.

It does not need to modify:

- LLM communication
- Speech-to-text
- Text-to-speech
- Pedagogical-style selection
- Adaptive interaction
- Research database logging

Its purpose is to support the evaluation procedure and reduce the need for participants to leave the immersive experience to read external instructions.

## Pilot Outcome

The initial pilot demonstrated that the main interaction architecture is usable enough to continue development and evaluation.

Participants were able to experience:

- Text interaction
- Voice interaction
- Different pedagogical styles
- Avatar-based spoken responses

The pilot also produced two useful categories of findings.

### Interaction Feedback

Voice recognition accuracy remains an area to observe and potentially improve, although the reported issues were not consistently reproducible.

### Evaluation Workflow Feedback

External task instructions created unnecessary interruption and memory demand, particularly for longer Socratic scenarios.

This was the strongest actionable design finding from the pilot.

## Next Development Iteration

The next development iteration will introduce task guidance directly inside the XR environment.

**Iteration 21 — In-XR User Testing Task Guidance**

The purpose of this iteration will be to reduce dependence on external task sheets while keeping the existing learning-companion architecture unchanged.
