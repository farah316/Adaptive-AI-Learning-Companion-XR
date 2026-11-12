# LLM Integration Development Iterations

This folder preserves the main implementation iterations created during the development and integration of the AI-driven XR Learning Companion.

The documented iterations cover the progression from initial OpenAI API connectivity to a research-ready XR prototype supporting persistent conversations, multiple tutoring personalities, Manual and Adaptive tutoring, Text and Voice communication, embodied avatar responses, in-XR evaluation guidance, and reliability refinements.

Each iteration records an important development stage, including implementation decisions, identified problems, modifications, testing, and validated solutions.

These files are preserved chronologically as development history and are not necessarily the latest production versions of individual components.

Current implementation snapshots are stored separately in the `code-snapshots` directory.


## Iteration History

### Iteration 01 — Initial API Key Detection

File: `iteration-01-initial-api-key-detection.cs`

The first implementation attempted to detect the OpenAI API key from a Windows environment variable.

The initial approach did not allow Unity to detect the API key successfully.

This iteration is preserved to document the original implementation and the identified problem.

---

### Iteration 02 — User-Scope API Key Detection

File: `iteration-02-user-scope-api-key-detection.cs`

The environment-variable lookup was modified to explicitly use the Windows User scope.

This allowed Unity to detect the API key successfully during development.

---

### Iteration 03 — Dynamic LLM Backend Integration

File: `iteration-03-dynamic-llm-backend-integration.md`

A Node.js backend was introduced and connected to the Unity XR prototype.

This established the first working dynamic interaction pipeline:

`Learner Input → Unity → Backend → LLM → Backend → Unity`

Learner questions could now be entered dynamically rather than being hard-coded.

---

### Iteration 04 — Conversation Accumulation and Scrolling

File: `iteration-04-conversation-accumulation-and-scrolling.md`

The conversation interface was extended so that multiple learner-companion turns remain visible during the active session.

A scrollable conversation area was introduced while keeping the question input and interaction controls accessible.

---

### Iteration 05 — Base Prompt Engineering Version 1

File: `iteration-05-base-prompt-engineering-v1.md`

A separate base prompt configuration was introduced.

The prompt established common AI Learning Companion behaviour including learner-friendly, learning-focused, clear, and concise responses.

---

### Iteration 06 — Conversational Context V1

File: `iteration-06-conversational-context-v1.md`

Same-session conversational context was introduced.

The AI Learning Companion could now use previous learner-companion turns when responding to context-dependent follow-up questions.

---

### Iteration 07 — Supportive Interaction Style V1

File: `iteration-07-supportive-interaction-style-v1.md`

The first dedicated educational interaction personality was implemented.

The Supportive style was designed and behaviourally tested across multiple learner situations.

---

### Iteration 08 — Directive Interaction Style V1

File: `iteration-08-directive-interaction-style-v1.md`

The Directive tutoring personality was introduced.

This style focused on clear, direct, structured guidance for the learner.

---

### Iteration 09 — Socratic Interaction Style V1

File: `iteration-09-socratic-interaction-style-v1.md`

The Socratic tutoring personality was introduced.

This style focused on encouraging reflection and reasoning through questions rather than immediately providing direct answers.

---

### Iteration 10 — Persistent Conversation Storage V1

File: `iteration-10-persistent-conversation-storage-v1.md`

Persistent conversation storage was introduced using the backend database architecture.

Learner-companion interactions could now be recorded beyond the temporary visible Unity conversation state.

---

### Iteration 11 — Manual and Adaptive Interaction Architecture

File: `iteration-11-manual-and-adaptive-interaction-architecture.md`

The tutoring system was extended to distinguish between Manual and Adaptive interaction.

This established the architecture required for participant-controlled tutoring personalities and automatically selected tutoring behaviour.

---

### Iteration 12 — Dynamic Manual Style Selection

File: `iteration-12-dynamic-manual-style-selection.md`

Manual tutoring mode was connected to dynamic personality selection.

Participants could select Supportive, Directive, or Socratic interaction during the research session.

---

### Iteration 13 — Adaptive Decision Layer V1

File: `iteration-13-adaptive-decision-layer-v1.md`

An Adaptive decision layer was introduced.

The system could automatically determine an appropriate tutoring personality based on the learner's interaction rather than requiring manual personality selection.

---

### Iteration 14 — Research Session Management

File: `iteration-14-research-session-management.md`

Structured research-session management was introduced.

Participant and session information could be initialized and associated with interaction records, supporting later evaluation and analysis.

---

### Iteration 15 — Voice Input and Speech-to-Text

File: `iteration-15-voice-input-and-speech-to-text.md`

Voice input was integrated into the XR prototype.

Participant speech could be recorded in Unity, sent to the backend speech-to-text service, and converted into text for interaction with the AI tutor.

---

### Iteration 16 — Text and Voice Communication Mode Architecture

File: `iteration-16-text-and-voice-communication-mode-architecture.md`

Text and Voice were formalized as separate communication modes.

Participants could select a communication mode and switch between Text and Voice within the same research session without changing the underlying participant or chat identity.

---

### Iteration 17 — Spoken Avatar Response and Style-Aware TTS

File: `iteration-17-spoken-avatar-response-and-style-aware-tts.md`

Text-to-Speech was integrated into Voice interaction.

The avatar could present AI-generated responses through speech, with TTS instructions influenced by the active tutoring personality.

---

### Iteration 18 — Avatar Lip-Sync and Speech Presentation Refinement

File: `iteration-18-avatar-lip-sync-and-speech-presentation-refinement.md`

Avatar speech presentation was refined.

Lip synchronization was connected to the generated speech while unnecessary talking and body-animation behaviour was reduced to maintain a more controlled embodied tutor presentation.

---

### Iteration 19 — Voice Transcript Review and Correction

File: `iteration-19-voice-transcript-review-and-correction.md`

The Voice workflow was changed so that recognized speech was not automatically submitted to the LLM.

Instead, the transcript appears in the existing question input field, allowing the participant to review and correct it before pressing Send.

---

### Iteration 20 — Avatar Speaking Close-Up Interaction

File: `iteration-20-avatar-speaking-close-up-interaction.md`

A speaking-focused avatar presentation was introduced.

Before avatar speech begins, the XR viewpoint smoothly moves to a head-and-shoulder close-up of the tutor.

The close-up remains during speech and returns through the existing camera workflow after the spoken response.

---

### Evaluation Milestone — Initial Pilot User Testing

Evaluation documentation:

`../../evaluation/initial-pilot-user-testing.md`

An initial formative pilot evaluation was conducted with four participants.

The pilot examined the usability of the prototype and testing procedure and identified several areas for refinement before the final evaluation.

A particularly important observation was the attention switching created by presenting testing activities outside XR.

The pilot findings directly informed later prototype iterations.

---

### Iteration 21 — In-XR User Testing Task Guidance

File: `iteration-21-in-xr-user-testing-task-guidance.md`

Testing guidance was integrated directly into the XR environment.

An independently movable task panel was implemented beside the conversation interface.

The final task guidance contains an introduction and eight optional activities designed to help participants explore Text and Voice interaction, the three tutoring personalities, and broader conversational capabilities while retaining freedom to ask their own questions.

---

### Iteration 22 — Voice Recording Interaction Refinement

File: `iteration-22-voice-recording-interaction-refinement.md`

The Voice recording interface was refined to provide a clearer recording state.

The interaction now follows:

`Mic → Recording → Stop → Speech-to-Text → Transcript Review → Send`

The existing STT and transcript-review architecture was preserved.

---

### Iteration 23 — TTS Reliability and Outdated Response Handling

File: `iteration-23-tts-reliability-and-outdated-response-handling.md`

The TTS workflow was refined to reduce delayed or outdated spoken responses.

Request-version tracking was introduced so that completed TTS requests can be checked against the currently valid response.

A controlled one-time retry was also introduced for the current TTS request when a temporary failure occurs.

The existing avatar speech, lip-sync, and speaking close-up architecture was preserved.

### Iteration 24 — Supportive Interaction Style Refinement

File: `iteration-24-supportive-interaction-style-refinement.md`

The Supportive interaction style was refined to create a clearer behavioural distinction from the Directive interaction style.

The updated prompt places greater emphasis on warm acknowledgement, collaborative language, manageable learning support, learner choice, and gentle non-judgmental correction.

The refinement preserves concise educational responses while reducing the tendency for Supportive interaction to behave like Directive guidance with only a warmer tone.

The Adaptive style-selection mechanism itself was not changed. Follow-up testing confirmed that Adaptive mode could transition between Supportive, Directive, and Socratic styles within the same conversation as the learner's expressed interaction need changed.

The latest refined Supportive prompt is preserved as `prompt-06-supportive-prompt-final-refinement.js`.

### Iteration 25 — Post-Evaluation Task Panel Refinement

File: `iteration-25-post-evaluation-task-panel-refinement.md`

Following the first six final user evaluation sessions and supervisor feedback, the in-XR task guidance panel was revised to provide more academically relevant learning interactions.

The panel title was finalized as **Task Panel**, and the panel was repositioned below the conversation panel. The final recorded Transform position is (4.3, 0.57, 2.2), with rotation (0, 0, 0).

The revised panel contains seven entries: one introductory guidance screen and six optional activities:

1. Data Security & Ethical Decision-Making
2. AI in Healthcare
3. Social Media Privacy
4. General Conversation
5. Would You Rather?
6. AI-Generated Content

The revised academic scenarios encourage discussion of ethical issues, privacy, security, reliability, responsibility, and critical reasoning. Participants can explore these topics using Supportive, Directive, and Socratic tutoring styles, with Text or Voice interaction as appropriate.

The existing Previous/Next navigation and independent grabbable panel interaction were retained. No changes to the LLM tutoring algorithms, backend architecture, or database schema are documented as part of this iteration.

The first six evaluation participants used the earlier task guidance configuration. Subsequent testing uses the revised configuration, and this distinction must be considered during evaluation analysis.

## Iteration 26: User-Controlled Task Activation and Context-Aware AI

Iteration 26 was informed by researcher observations during the final user evaluation phase. The researcher identified that learners needed to manually explain task scenarios to the AI companion, even though the scenarios were already displayed in the XR Task Guidance Panel.

To reduce unnecessary interaction effort, a user-controlled task activation mechanism was introduced. When a learner selects "Use This Task", the active scenario is automatically included in the LLM request.

### Code Snapshots

- `unity-csharp/code-15-task-guidance-manager.cs`  
  Implements task activation, deactivation, independent task navigation, and activation-button visibility.

- `unity-csharp/code-16-task-aware-llm-manager.cs`  
  Retrieves the active task context and includes it in the Unity-to-backend conversation request.

- `backend-javascript/code-14-task-aware-backend-server.js`  
  Receives the active scenario and integrates it into the LLM instructions while preserving the existing tutoring styles.

- `prompt-engineering/prompt-07-task-context-instructions.js`  
  Documents the task-context prompt instructions used to support scenario-related questions and follow-up interactions.

### Validation

The implementation was functionally tested in the Meta Quest 3S. Backend logs confirmed that active task context was transmitted and used during AI interactions.

This refinement was not separately evaluated through a formal post-implementation participant study.

## Iteration 27: Natural Avatar Eye Blinking

Iteration 27 was informed by feedback from one participant during the final user evaluation phase. The participant raised the issue of eye blinking, drawing attention to the avatar's static facial appearance and potential robotic impression.

The researcher introduced automatic eye blinking using the existing facial blend shapes.

### Code Snapshot

- `unity-csharp/code-17-avatar-eye-blink.cs`  
  Implements automatic eye blinking using the `eyeBlinkLeft` and `eyeBlinkRight` blend shapes, randomized intervals, smooth transitions, and occasional double blinking.

### Validation

The feature was deployed and visually tested in the Meta Quest 3S. The researcher confirmed that automatic eye blinking was functioning.

No separate formal participant evaluation was conducted to measure changes in perceived naturalness, engagement, or usability.

---

## Current Iteration Status

| Iteration | Main Focus | Status |
|---|---|---|
| 01 | Initial API key detection | Completed — issue identified |
| 02 | User-scope API key detection | Completed — working |
| 03 | Dynamic LLM backend integration | Completed |
| 04 | Conversation accumulation and scrolling | Completed |
| 05 | Base prompt engineering | Completed |
| 06 | Conversational context | Completed |
| 07 | Supportive tutoring personality | Completed |
| 08 | Directive tutoring personality | Completed |
| 09 | Socratic tutoring personality | Completed |
| 10 | Persistent conversation storage | Completed |
| 11 | Manual and Adaptive architecture | Completed |
| 12 | Dynamic Manual style selection | Completed |
| 13 | Adaptive decision layer | Completed |
| 14 | Research session management | Completed |
| 15 | Voice input and speech-to-text | Completed |
| 16 | Text and Voice communication architecture | Completed |
| 17 | Spoken avatar response and style-aware TTS | Completed |
| 18 | Avatar lip-sync and speech presentation | Completed |
| 19 | Voice transcript review and correction | Completed |
| 20 | Avatar speaking close-up interaction | Completed |
| 21 | In-XR user testing task guidance | Completed and headset validated |
| 22 | Voice recording interaction refinement | Completed and headset validated |
| 23 | TTS reliability and outdated-response handling | Implemented; continued validation through repeated Voice interaction |
| 24 | Supportive interaction style refinement | Completed and behaviour validated |
| 25 | Post-evaluation Task Panel refinement and academic ethics tasks | Completed; revised configuration prepared for subsequent evaluation |
| 26 | User-controlled task activation and context-aware AI interaction | Completed and headset validated |
| 27 | Natural avatar eye blinking based on participant feedback | Completed and headset validated |


## Current Prototype Capabilities

The current XR Learning Companion supports:

- Dynamic AI conversation through the backend
- Same-session conversational context
- Persistent interaction storage
- Research participant and session identification
- Supportive tutoring personality
- Directive tutoring personality
- Socratic tutoring personality
- Manual tutoring mode
- Adaptive tutoring mode
- Text communication
- Voice communication
- Speech-to-text transcription
- Voice transcript review and correction before submission
- Switching between Text and Voice within the same session
- Style-aware Text-to-Speech
- Embodied avatar spoken responses
- Avatar lip synchronization
- Controlled avatar speaking presentation
- Speaking close-up interaction
- In-XR testing guidance
- Six optional evaluation activities in the revised Task Panel
- Academic and ethical discussion scenarios covering Data Security, AI in Healthcare, Social Media Privacy, and AI-Generated Content
- General Conversation and Socratic Would You Rather activities
- One introductory guidance screen and Previous/Next task navigation
- Independent movable conversation and task panels
- Explicit Mic-to-Stop recording feedback
- TTS outdated-response protection
- Controlled TTS retry behaviour
- Database logging of research interactions


## Code Snapshots

Important tested implementation snapshots are stored under:

`code-snapshots/`

The snapshots are separated into:

- `unity-csharp/`
- `backend-javascript/`
- `prompt-engineering/`

These snapshots preserve important development states without requiring historical iteration files to be overwritten.

The latest Unity snapshots include the current:

- Session management implementation
- Voice interaction implementation
- LLM and TTS interaction implementation

Existing avatar, backend, database, and prompt snapshots are retained where those components were not changed by the latest refinements.


## Evaluation Documentation

Evaluation-related documentation is stored separately under:

`02-prototype-development/evaluation/`

This currently includes:

- `initial-pilot-user-testing.md`
- `final-user-evaluation-design.md`

The separation keeps prototype implementation history distinct from research evaluation design and findings.



## Current Development Stage

The XR Learning Companion has progressed from early LLM integration to a working XR prototype with completed initial user evaluation sessions.

The initial pilot evaluation was completed, followed by six formal participant evaluation sessions using the earlier task guidance configuration.

Following these six sessions, the researcher introduced further prototype refinements based on researcher observations, participant feedback, and supervisor recommendations.

These refinements include:

- **Iteration 25:** Revised Task Panel with six optional learning activities, including academic and ethical discussion scenarios.
- **Iteration 26:** User-controlled task activation and context-aware AI interaction, allowing the active task scenario to be provided automatically to the LLM.
- **Iteration 27:** Automatic avatar eye blinking following feedback from one participant about the avatar's static appearance.

The new task-context functionality and avatar eye-blinking behaviour were functionally tested on Meta Quest 3S.

The refined prototype has not yet undergone additional formal participant evaluation.

The project is currently preparing for further user evaluation using the refined prototype, followed by analysis and MSc thesis reporting.


## Next Steps

The next milestone is to conduct additional participant evaluation sessions using the refined XR Learning Companion.

The additional evaluation will focus on:

- XR usability and interaction experience
- Text and Voice communication
- Supportive, Directive, and Socratic tutoring styles
- Manual and Adaptive tutoring modes
- Academic and ethical discussions using the revised Task Panel
- User-controlled task activation and context-aware AI responses
- Avatar communication, appearance, and eye-blinking behaviour
- Perceived learning support and engagement
- Participant preferences and qualitative feedback

Evaluation analysis will distinguish between the initial six participants who used the earlier task guidance configuration and subsequent participants who use the refined prototype.

Selected anonymized participant dialogues may be used in the thesis to illustrate tutoring-style behaviour, learner reasoning, and potential educational applications.

Findings will be interpreted using interaction records, researcher observations, participant comments, and questionnaire responses.

The study will not claim objectively measured improvements in learning outcomes.

The final evaluation findings will be documented after the additional participant sessions and relevant data analysis have been completed.
