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

The project also explores how different educational interaction styles can be incorporated into the learning companion.

---

## Research Questions

The current research questions are:

**RQ1.** How can an LLM-based AI learning companion be designed to support meaningful learning interactions within an XR learning environment?

**RQ2.** How do learners experience interacting with an AI learning companion in terms of usability, engagement, perceived learning support, and overall user experience?

**RQ3.** What are the benefits, challenges, and design considerations of using different educational interaction styles in an AI learning companion for XR learning environments?

These research questions may be refined based on the literature review, prototype development, evaluation design, and supervisor feedback.

---

## Target Users and Educational Scope

The learning companion is intended for students from diverse educational and disciplinary backgrounds rather than learners from one specific academic subject.

The system is therefore being designed as a broadly applicable educational learning companion rather than a subject-specific tutoring system.

Learners should be able to discuss different educational topics with the AI companion while the interaction remains focused on learning.

The intention is not to build a general-purpose chatbot. The primary role of the AI companion is to support educational interaction within an immersive XR environment.

The exact participant sample and evaluation criteria will be defined later based on the study design, practical recruitment possibilities, literature review, and supervisor feedback.

---

## Educational Interaction Styles

The initial prototype will explore three educational interaction styles.

### Supportive

The AI companion provides encouragement, reassurance, and positive feedback to help learners remain motivated and confident.

### Directive

The AI companion provides structured explanations, step-by-step guidance, and clear instructions when learners require direct assistance.

### Socratic

The AI companion encourages learners to think independently by asking reflective questions instead of immediately providing complete answers.

These are treated as different educational approaches within the same learning companion rather than as separate AI systems.

How these interaction styles should be presented, selected, or adapted will be refined during the research and design process.

---

## Proposed Prototype

The planned prototype is expected to include:

- an XR learning environment developed in Unity,
- Meta Quest 3S integration,
- an AI avatar acting as the learning companion,
- LLM-based conversational interaction,
- text and/or voice communication,
- Supportive, Directive, and Socratic interaction styles,
- a short educational activity or learning scenario,
- user feedback collection for evaluation.

The focus is not on developing a large or graphically complex virtual world. The main focus is investigating meaningful educational interaction between learners and an AI companion inside XR.

---

## Research Methodology

The thesis follows an iterative Design Science Research (DSR) approach.

The research process is organized into the following stages:

### Phase 0: Preparation

- Finalize the research proposal
- Establish the technical development environment
- Learn the required Unity and C# fundamentals
- Prepare XR development tools
- Perform initial XR tests
- Establish project documentation and version control

### Phase 1: Literature Review and State of the Art

The literature review will investigate areas including:

- XR learning environments
- Generative AI in education
- AI learning companions
- Pedagogical agents
- Intelligent Tutoring Systems
- Large Language Models in education
- Human-AI interaction
- Educational interaction and guidance strategies

The literature will be used to identify existing approaches, limitations, research gaps, and design implications for the prototype.

### Phase 2: System Design

The system design phase will define and refine:

- the learning scenario,
- interaction flow,
- AI learning companion behaviour,
- XR environment,
- educational interaction styles,
- system architecture.

### Phase 3: Prototype Development

The prototype will be developed iteratively using Unity and Meta Quest 3S.

LLM interaction and suitable text and/or voice communication technologies will be investigated and integrated based on technical feasibility and the research requirements.

### Phase 4: Iterative Testing and Refinement

The prototype will be tested and refined throughout development.

Technical issues, interaction problems, design decisions, and feedback will be documented continuously.

### Phase 5: User Evaluation

The final prototype will be evaluated with users.

The evaluation is expected to investigate aspects such as:

- usability,
- engagement,
- perceived learning support,
- overall user experience,
- experiences with different educational interaction styles.

The final evaluation design and participant criteria will be refined based on the literature review, prototype maturity, practical feasibility, and supervisor feedback.

---

## Technology

Current and planned technologies include:

- Unity
- C#
- OpenXR
- XR Interaction Toolkit
- Meta Quest 3S
- Large Language Models (LLMs)
- AI avatar interaction
- Text and/or voice-based interaction

Specific external AI and voice services will be selected only after technical investigation and testing.

---

## Current Progress

### Completed

- [x] Master's thesis proposal prepared and accepted
- [x] Initial project scope defined
- [x] Initial research questions defined
- [x] Unity installed and configured
- [x] XR project created
- [x] Basic XR development environment established
- [x] C# scripting environment configured
- [x] Basic `Hello World` test successfully executed
- [x] Initial TextMeshPro test performed
- [x] GitHub repository created
- [x] Research and development documentation process started

### In Progress / Next Steps

- [ ] Complete Meta Quest 3S setup and device testing
- [ ] Run and test the Unity XR project on the headset
- [ ] Conduct structured literature review
- [ ] Build the literature matrix
- [ ] Identify and document research-gap evidence
- [ ] Refine the learning scenario
- [ ] Design the initial system architecture
- [ ] Investigate LLM integration
- [ ] Investigate text and voice interaction options
- [ ] Investigate suitable text-to-speech technology
- [ ] Develop the first AI learning companion prototype
- [ ] Refine the three educational interaction styles
- [ ] Plan iterative testing
- [ ] Design the final user evaluation

---

## Research Documentation Strategy

This repository is intended to serve as both a development repository and a structured research record.

Documentation will be maintained for:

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
- experiments and evaluation,
- limitations,
- thesis-writing notes.

For important research and design decisions, the aim is to maintain traceability between:

**Literature → Research Gap → Research Question → Design Decision → Implementation → Evaluation → Thesis Finding**

This documentation process is intended to make the final thesis writing more systematic and evidence-based.

---

## Project Status

**Status:** Active development and research

The project is currently in the preparation and early research/development stage. The system design, learning scenario, adaptation strategy, technology choices, and evaluation methodology will be refined progressively based on literature, implementation experience, testing, and supervisor feedback.
