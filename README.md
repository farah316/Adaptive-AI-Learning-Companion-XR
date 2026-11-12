# Designing and Evaluating an Adaptive LLM-Based AI Learning Companion in XR Learning Environments

## Master's Thesis Project

This repository documents the research, design, development, and evaluation of an adaptive LLM-based AI learning companion for Extended Reality (XR) learning environments.

The project investigates how an AI learning companion can support meaningful educational interaction inside an immersive XR environment. Rather than functioning only as a question-answering chatbot, the companion is intended to support learners through explanation, guidance, feedback, reflection, and different educational interaction styles.

---

## Research Problem

Current AI learning tools can answer a wide range of questions, but they do not always provide meaningful educational guidance. At the same time, XR learning environments can provide immersive and interactive experiences, but they do not always include intelligent educational dialogue.

This project therefore investigates the following overall problem:

> How can an adaptive LLM-based AI learning companion be designed and evaluated to support meaningful learning interactions in XR learning environments?

---

## Research Goal

The goal of this thesis is to design, implement, and evaluate an adaptive AI learning companion for XR learning environments.

The companion should be able to:

- answer educational questions,
- explain concepts,
- guide learners through learning activities,
- provide constructive feedback,
- encourage reflection,
- maintain a learning-focused conversation.

The project also explores how different educational interaction styles can be incorporated into the learning companion and how learners experience these styles during interaction.

---

## Research Questions

The research questions are:

**RQ1.** How can an LLM-based AI learning companion be designed to support meaningful learning interactions within an XR learning environment?

**RQ2.** How do learners experience interacting with an AI learning companion in terms of usability, engagement, perceived learning support, and overall user experience?

**RQ3.** What are the benefits, challenges, and design considerations of using different educational interaction styles in an AI learning companion for XR learning environments?

---

## Target Users and Educational Scope

The learning companion is intended for students from diverse educational and disciplinary backgrounds rather than learners from one specific academic subject.

The system is therefore designed as a broadly applicable educational learning companion rather than a subject-specific tutoring system.

Learners can discuss different educational and general learning-related topics with the AI companion while the interaction remains focused on learning, guidance, reflection, and exploration.

The intention is not to build a general-purpose chatbot. The primary role of the AI companion is to support educational interaction within an immersive XR environment.

---

## Educational Interaction Styles

The prototype implements three educational interaction styles.

### Supportive

The AI companion provides encouragement, reassurance, and learner-sensitive guidance.

The Supportive style is intended to help learners remain motivated and confident when a topic or situation feels difficult, confusing, or stressful.

### Directive

The AI companion provides structured, clear, and direct guidance.

The Directive style is intended for situations where learners may benefit from explicit recommendations, explanations, or next steps.

### Socratic

The AI companion encourages learners to think independently through reflective questions.

Rather than immediately providing a complete answer, the Socratic style can encourage the learner to examine reasoning, assumptions, alternatives, or possible consequences.

These interaction styles are implemented as different educational behaviours within the same AI learning companion rather than as separate AI systems.

---

## Manual and Adaptive Tutoring

The prototype supports two approaches to controlling the tutoring interaction style.

### Manual Mode

In Manual mode, the learner selects the desired educational interaction style.

The learner can choose between:

- Supportive
- Directive
- Socratic

This provides direct learner control over the tutoring behaviour.

### Adaptive Mode

In Adaptive mode, the system automatically determines an appropriate educational interaction style based on the current learner interaction.

This allows the research prototype to explore both learner-controlled and automatically adapted tutoring behaviour.

---

## Implemented Prototype

The current prototype includes:

- an XR learning environment developed in Unity,
- Meta Quest 3S integration,
- an embodied AI avatar acting as the learning companion,
- LLM-based conversational interaction,
- conversational context across interaction turns,
- Text communication,
- Voice communication,
- Speech-to-Text transcription,
- transcript review and correction before submission,
- Text-to-Speech avatar responses,
- avatar lip synchronization,
- Supportive, Directive, and Socratic interaction styles,
- Manual and Adaptive tutoring modes,
- persistent interaction logging,
- participant and research-session management,
- an independently movable conversation interface,
- an independently movable in-XR task-guidance panel,
- avatar speaking close-up interaction,
- structured evaluation activities.

The focus is not on developing a large or graphically complex virtual world.

The primary research focus is the interaction between the learner and the adaptive AI learning companion inside XR.

---

## Interaction Flow

A typical research session follows this sequence:

1. The participant enters the required session information.
2. The research session begins.
3. The participant selects Text or Voice communication.
4. The participant interacts with the AI learning companion.
5. Supportive, Directive, and Socratic interaction styles can be explored.
6. Tutoring behaviour can operate in Manual or Adaptive mode.
7. The participant can switch between Text and Voice without ending the session.
8. Optional in-XR activities can be used to explore different prototype features.
9. Interaction information is stored through the research logging architecture.
10. The participant ends the session and completes the post-session evaluation.

---

## Text Interaction

Text mode allows the participant to enter questions directly through the XR conversation interface.

The question is sent through the backend to the LLM, and the AI learning companion's response is displayed in the conversation panel.

Previous interaction turns are maintained as conversational context during the session.

---

## Voice Interaction

Voice mode supports spoken learner interaction.

The current Voice workflow is:

**Mic → Recording → Stop → Speech-to-Text → Transcript Review → Send**

The participant starts recording using the microphone control.

During recording, the microphone control changes to an explicit Stop control.

After the participant stops recording:

1. The captured audio is processed.
2. The audio is sent to the Speech-to-Text service.
3. The recognized transcript appears in the existing question input.
4. The participant can review and correct the transcript.
5. The participant manually presses Send.

This design allows the participant to verify what the speech-recognition system understood before the question is submitted to the AI tutor.

---

## Spoken Avatar Interaction

In Voice mode, the AI tutor can present responses through the embodied avatar using Text-to-Speech.

The spoken-response pipeline includes:

- LLM-generated tutor response,
- style-aware TTS generation,
- avatar audio playback,
- lip synchronization,
- speaking-focused avatar presentation.

The avatar uses a restrained presentation rather than continuous body or hand gestures.

During development, additional talking animations were explored, but excessive movement appeared less natural for the intended tutor presentation.

The final prototype therefore emphasizes voice, facial presentation, and lip synchronization.

---

## Avatar Speaking Close-Up

Before a spoken tutor response begins, the XR viewpoint smoothly moves to a head-and-shoulder close-up of the avatar.

The close-up remains while the tutor speaks and returns through the existing camera workflow after the spoken response.

This presentation is intended to direct attention toward the embodied tutor during spoken communication.

---

## TTS Reliability

Repeated Voice testing identified a reliability issue involving asynchronous TTS requests.

A delayed earlier TTS response could potentially complete during a later interaction.

The current implementation therefore includes TTS request-version tracking.

Outdated completed TTS responses can be rejected when they no longer correspond to the currently valid tutor response.

The current TTS request can also retry once after a temporary request failure.

The retry is intentionally limited to prevent repeated or infinite retry behaviour.

---

## In-XR Evaluation Guidance

Initial pilot testing identified an interaction problem with presenting evaluation activities outside the XR headset.

Participants needed to move their attention between the headset and an external laptop to read the testing instructions.

To reduce this attention switching, task guidance was integrated directly into the XR environment.

The final implementation includes an independently movable task panel.

The panel provides:

- introductory guidance,
- the current activity,
- activity category,
- communication-mode guidance,
- interaction-style guidance where required,
- example questions,
- Previous navigation,
- Next navigation.

The task panel is independent from the main conversation panel and can be repositioned separately.

---

## Final In-XR Activities

The final evaluation guidance includes eight optional activities.

### Task 1 — General Conversation

Text-based discussion about a hobby or free-time interest.

### Task 2 — Everyday Decision

Voice-based discussion involving a decision from studies or everyday life.

### Task 3 — Supportive Interaction

Text interaction designed to explore the Supportive educational style.

### Task 4 — Directive Interaction

Voice interaction designed to explore the Directive educational style.

### Task 5 — Socratic Interaction

Voice interaction designed to explore Socratic questioning through a scenario involving AI, education, and privacy.

### Task 6 — Would You Rather?

A conversational activity in which the learner makes a choice and can ask the tutor to challenge the reasoning or present another perspective.

### Task 7 — Imagine the Future

A discussion about possible future changes in technology, education, work, transport, entertainment, or everyday life.

### Task 8 — Create Something Together

A collaborative activity in which the learner and tutor develop a new idea together.

The activities are guidance rather than mandatory scripts.

Participants are free to formulate their own questions, modify the examples, or discuss other topics.

---

## Research Methodology

The thesis follows an iterative Design Science Research (DSR) approach.

The research process is organized into the following stages.

### Phase 0: Preparation

Activities include:

- research proposal preparation,
- technical development-environment setup,
- Unity and C# preparation,
- XR development setup,
- initial XR testing,
- project documentation,
- version control.

### Phase 1: Literature Review and State of the Art

The literature review investigates areas including:

- XR learning environments,
- Generative AI in education,
- AI learning companions,
- pedagogical agents,
- Intelligent Tutoring Systems,
- Large Language Models in education,
- Human-AI interaction,
- educational interaction and guidance strategies.

The literature is used to identify existing approaches, limitations, research gaps, and design implications for the prototype.

### Phase 2: System Design

The system-design phase addresses:

- learning interaction design,
- interaction flow,
- AI learning companion behaviour,
- XR environment design,
- educational interaction styles,
- Manual and Adaptive tutoring,
- system architecture,
- evaluation requirements.

### Phase 3: Prototype Development

The prototype was developed iteratively using Unity and Meta Quest 3S.

Development included:

- LLM integration,
- prompt engineering,
- conversation management,
- tutoring-style implementation,
- persistent interaction storage,
- session management,
- Text interaction,
- Voice interaction,
- Speech-to-Text,
- Text-to-Speech,
- avatar interaction,
- lip synchronization,
- adaptive tutoring,
- in-XR evaluation guidance.

### Phase 4: Iterative Testing and Refinement

Technical and interaction behaviour was tested repeatedly during development.

This included:

- Unity testing,
- Meta Quest headset testing,
- interaction-flow validation,
- Voice testing,
- avatar presentation testing,
- database validation,
- initial pilot user testing.

Pilot observations were used to refine the prototype before the final evaluation.

### Phase 5: User Evaluation

The prototype has been prepared for the final user evaluation.

The evaluation investigates:

- usability,
- Text and Voice interaction,
- engagement,
- perceived learning support,
- Supportive, Directive, and Socratic interaction,
- Manual and Adaptive tutoring,
- avatar communication and appearance,
- in-XR task guidance,
- overall user experience,
- participant preferences,
- qualitative feedback.

Teacher interviews are also included to provide professional perspectives on educational use and broader deployment considerations.

---

## Research Questions and Evaluation Connection

The prototype and evaluation are designed to provide evidence relevant to the three research questions.

### RQ1 — Design

The documented prototype-development process contributes to understanding how an LLM-based AI learning companion can be designed for meaningful interaction in XR.

Relevant implementation areas include:

- embodied XR interaction,
- LLM integration,
- conversational context,
- educational interaction styles,
- Manual and Adaptive tutoring,
- Text and Voice communication,
- avatar interaction,
- session and interaction logging.

### RQ2 — Learner Experience

The final user evaluation investigates learner experience through areas including:

- usability,
- engagement,
- perceived learning support,
- communication-mode experience,
- avatar experience,
- overall satisfaction,
- qualitative participant feedback.

### RQ3 — Educational Interaction Styles

The evaluation specifically examines:

- whether learners notice differences between Supportive, Directive, and Socratic interaction,
- which style learners prefer,
- which style learners perceive as helpful,
- benefits and challenges of different tutoring styles,
- Manual versus Adaptive tutoring,
- teacher perspectives on different tutoring behaviours.

---

## Technology, Software, and Devices

The current prototype uses a combination of XR, AI, backend, interaction, and research technologies.

### XR Hardware

- **Meta Quest 3S** — primary XR headset used for prototype development and user testing.

### XR and Application Development

- **Unity 6.5** — primary XR application-development environment.
- **C#** — Unity application and interaction logic.
- **OpenXR** — XR platform integration.
- **XR Interaction Toolkit** — XR interaction, controller, UI, and grab-interaction support.
- **TextMeshPro** — text rendering and input within the Unity interface.

### AI and Language Interaction

- **OpenAI API** — AI services used by the prototype.
- **Large Language Model interaction** — conversational tutor-response generation.
- **Speech-to-Text** — conversion of participant Voice input into editable text.
- **Text-to-Speech** — generation of spoken avatar responses.
- **Prompt engineering** — configuration of common tutor behaviour and the Supportive, Directive, and Socratic interaction styles.

### Backend

- **Node.js**
- **JavaScript**

The backend coordinates communication between the Unity application and external AI services.

It supports operations including:

- conversational requests,
- Speech-to-Text,
- Text-to-Speech,
- session-related interaction processing,
- persistent interaction logging.

### Avatar and Interaction Systems

The prototype includes:

- embodied AI avatar interaction,
- avatar audio playback,
- lip synchronization,
- avatar speaking close-up,
- Text interaction,
- Voice interaction,
- transcript review,
- Manual tutoring,
- Adaptive tutoring,
- Supportive interaction,
- Directive interaction,
- Socratic interaction.

### Development and Documentation

- **Git** — version control.
- **GitHub** — source-code and research-development documentation.
- **Google Forms** — post-session questionnaire for the final user evaluation.

---

## Initial Pilot User Testing

An initial formative pilot evaluation was completed before the final evaluation stage.

Four participants took part:

- two participants from primary/secondary-school educational contexts,
- two Master's-level participants.

The purpose of the pilot was primarily to identify:

- usability issues,
- interaction difficulties,
- testing-procedure problems,
- understanding of tutoring personalities,
- areas requiring refinement.

Because the pilot involved only four participants, its observations are treated as formative and descriptive rather than as statistical evidence.

---

## Pilot-Informed Refinements

The pilot informed several later design decisions.

These included:

- moving testing guidance from an external laptop into XR,
- creating an independently movable task panel,
- refining and expanding the evaluation activities,
- clarifying that participants can formulate their own questions,
- encouraging exploration of all three tutoring styles,
- refining the Voice recording interaction,
- preparing a structured final questionnaire,
- improving TTS reliability.

---

## Final User Evaluation

The final post-session questionnaire has been prepared to collect structured and qualitative participant feedback.

The questionnaire covers:

1. Participant Information
2. Overall XR Experience and Usability
3. Text and Voice Interaction
4. Supportive, Directive, and Socratic Tutoring Personalities
5. Manual and Adaptive Tutoring
6. Avatar and Communication Experience
7. In-XR Task Guidance
8. Overall Learning Experience
9. Final Feedback

The avatar evaluation also considers whether the avatar appears natural, believable, professional, appropriate for learning, comfortable, strange, unsettling, or uncanny.

Final evaluation results will only be documented after participant data collection and analysis are completed.

---

## Teacher Interviews

Semi-structured teacher interviews are included to complement the participant evaluation.

Common interview topics include:

- educational potential,
- impact on students,
- impact on teaching practice,
- different tutoring personalities,
- Adaptive AI tutoring,
- incorrect or misleading AI guidance,
- student dependency,
- critical thinking,
- teacher oversight,
- trust and responsibility,
- real-world adoption,
- required improvements.

Additional perspectives include:

### Human-Computer Interaction

HCI-oriented questions examine:

- interaction design,
- usability,
- avatar interaction,
- Text and Voice interaction,
- avatar appearance,
- voice,
- lip synchronization,
- comfort,
- trust,
- engagement.

### Data Security

Data-Security-oriented questions examine:

- student data,
- Voice data,
- speech transcripts,
- conversation history,
- learning-related information,
- privacy risks,
- technical safeguards,
- organisational safeguards,
- requirements for real educational deployment.

---

## Informal Language Observation

The prototype is primarily developed and evaluated in English.

During informal development testing, the system was also able to understand spoken Danish and respond in Danish through both text and speech.

This is treated as an informal development observation rather than as a formally evaluated multilingual feature.

Bengali interaction was also explored informally. Spoken interaction was possible, while Bengali text rendering exposed a limitation in the current Unity text/font configuration.

Multilingual interaction is not a primary evaluation objective of the current thesis.

---

## Current Progress

### Research and Preparation

- [x] Master's thesis proposal prepared and accepted
- [x] Initial project scope defined
- [x] Research problem defined
- [x] Research questions defined
- [x] Research and development documentation process established
- [x] GitHub repository created
- [x] Literature-review documentation initiated
- [x] Research-gap documentation initiated

### XR Development

- [x] Unity installed and configured
- [x] XR project created
- [x] C# scripting environment configured
- [x] Meta Quest 3S development setup completed
- [x] Unity XR project tested on Meta Quest 3S
- [x] XR interaction environment implemented
- [x] XR UI interaction implemented

### AI Learning Companion

- [x] LLM backend integration
- [x] Dynamic learner questions
- [x] Conversation accumulation
- [x] Conversational context
- [x] Base prompt engineering
- [x] Supportive interaction style
- [x] Directive interaction style
- [x] Socratic interaction style
- [x] Manual tutoring architecture
- [x] Adaptive tutoring architecture
- [x] Dynamic Manual style selection
- [x] Adaptive decision layer

### Research Session and Data

- [x] Persistent conversation storage
- [x] Research-session management
- [x] Participant identification
- [x] Interaction logging
- [x] Interaction-style logging
- [x] Communication-mode logging

### Text and Voice Interaction

- [x] Text communication
- [x] Voice recording
- [x] Speech-to-Text
- [x] Text and Voice communication-mode architecture
- [x] Communication-mode switching within the same session
- [x] Voice transcript review and correction
- [x] Mic-to-Stop recording-state feedback

### Avatar Interaction

- [x] Text-to-Speech
- [x] Style-aware spoken avatar responses
- [x] Avatar lip synchronization
- [x] Controlled avatar speaking behaviour
- [x] Avatar speaking close-up
- [x] TTS outdated-response protection
- [x] Controlled one-time TTS retry


### Evaluation

- [x] Initial pilot user testing
- [x] Pilot observations documented
- [x] Pilot-informed prototype refinements
- [x] In-XR task guidance implemented
- [x] Eight final evaluation activities prepared for the initial evaluation version
- [x] Final questionnaire prepared
- [x] Initial final user-evaluation design documented
- [x] Initial six participant evaluation sessions completed
- [x] Initial evaluation observations documented
- [x] Iteration 25: Task Panel revised with six optional learning activities
- [x] Iteration 26: User-controlled task activation and context-aware AI implemented
- [x] Iteration 27: Automatic avatar eye blinking implemented
- [x] Refined prototype features functionally validated on Meta Quest 3S
- [ ] Conduct additional participant evaluation using the refined prototype
- [ ] Analyse questionnaire data
- [ ] Analyse qualitative participant feedback
- [ ] Compare findings across prototype versions, considering the differences in task guidance
- [ ] Document final evaluation findings
- [ ] Integrate evaluation findings into the thesis

---

## Research Documentation Strategy

This repository serves as both a development repository and a structured research record.

Documentation is maintained for:

- literature review,
- paper summaries,
- related work,
- research-gap evidence,
- research questions,
- system requirements,
- system architecture,
- design decisions and their rationale,
- development progress,
- technical problems and solutions,
- supervisor feedback,
- prototype iterations,
- pilot evaluation,
- final evaluation design,
- experiments and evaluation,
- limitations,
- thesis-writing notes.

For important research and design decisions, the aim is to maintain traceability between:

**Literature → Research Gap → Research Question → Design Decision → Implementation → Evaluation → Thesis Finding**

This documentation process is intended to make the final thesis writing more systematic and evidence-based.

---

## Development Documentation

The detailed prototype-development history is maintained under:

`02-prototype-development/development-iterations/`

The LLM integration documentation currently contains **24 development iterations**.

These iterations preserve the progression from early API integration to the current research-ready prototype.

Important tested code states are preserved separately under the code-snapshot directories so that historical development documentation does not need to be overwritten.

[Adaptive Interaction Design Rationale](02-prototype-development/adaptive-interaction-design-rationale.md) — Explains the context-sensitive selection of Supportive, Directive, and Socratic interaction styles, including natural conversation handling, ambiguity, and design limitations.

---

## Evaluation Documentation

Evaluation documentation is maintained separately under:

`02-prototype-development/evaluation/`

Current evaluation documents include:

- `initial-pilot-user-testing.md`
- `final-user-evaluation-design.md`

Final evaluation findings will be added after the corresponding evaluation sessions and analysis are completed.

---

## Project Status

**Status: Initial Six Evaluation Sessions Completed; Refined Prototype Prepared for Additional User Evaluation**

The XR Learning Companion has progressed through prototype development, LLM integration, adaptive tutoring, text and voice interaction, embodied avatar implementation, and user evaluation.

Six participants have completed the initial final user evaluation sessions.

Following these sessions, the researcher introduced further refinements based on researcher observations, participant feedback, and supervisor recommendations.

### Post-Evaluation Development Refinements

- **Iteration 25:** Revised the Task Panel to include six optional learning activities, including academic and ethical discussion scenarios.
- **Iteration 26:** Implemented user-controlled task activation and automatic transfer of the selected task scenario to the LLM, reducing the need for learners to manually explain the complete scenario.
- **Iteration 27:** Implemented automatic avatar eye blinking following feedback from one participant about the avatar's static and potentially robotic appearance.

The refined prototype has been functionally tested in Meta Quest 3S.

### Additional User Evaluation

The researcher plans to conduct additional user evaluation sessions using the refined prototype.

These sessions will use the updated Academic Task Panel, user-controlled task activation, automatic task-context integration, and avatar eye-blinking functionality.

The additional sessions will provide further evidence about usability, interaction experience, tutoring styles, and perceived learning support.

The initial six evaluation sessions and the planned additional sessions will be documented separately to preserve the distinction between prototype versions.

### Current Research Activities

- Analysis of the initial six participant evaluation sessions.
- Preparation for additional evaluation sessions using the refined prototype.
- Collection and analysis of additional participant feedback.
- Analysis of questionnaire responses and interaction records.
- Documentation of prototype iterations, research findings, and limitations.
- Preparation of the MSc thesis.

### Evaluation Scope

The research focuses on usability, user experience, engagement, and perceived learning support.

The study does not claim objectively measured improvements in learning outcomes.

No teacher interviews have been conducted as part of the study.
