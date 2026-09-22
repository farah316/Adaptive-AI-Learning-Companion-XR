# Literature Matrix

This file tracks the academic literature used in the thesis and documents how each source contributes to the research problem, design decisions, research gap, and research questions.

| ID | Reference | Research Area | Main Purpose | Method / Context | Key Findings | Limitations / Gap | Relevance to This Thesis | What We Take From It | Related RQ | Status |
|---|---|---|---|---|---|---|---|---|---|---|
| P01 | Lang et al. (2024), *The Roles of Pedagogical Agent’s Emotional Support: Dynamics Between Emotions and Learning Strategies in Multimedia Learning* | Pedagogical agents / emotional support | Investigate how emotional support from a pedagogical agent affects learner emotions, motivation, learning gain, and learning strategies | Two experiments using an intelligent tutoring system; Experiment 1 compared supportive vs. non-supportive pedagogical agents with 60 participants | A supportive pedagogical agent reduced learner frustration and improved learning gain; emotional support also influenced the learning strategies used after different emotional states | Supportive behaviour did not significantly increase intrinsic motivation; study was not conducted in XR and did not compare the three interaction styles proposed in this thesis | Provides direct evidence that “supportive” is an established pedagogical-agent interaction concept and supports the design of an AI companion that gives reassurance, encouragement, and emotional support | Use supportive interaction as an evidence-based pedagogical behaviour rather than an invented personality label | RQ1, RQ3 | Read / Verified |
| P02 | Annese et al. (2022), *Tutor’s Role in WhatsApp Learning Groups: A Quali-Quantitative Methodological Approach* | Tutoring / adaptive tutoring styles / higher education | Investigate how academic tutors adapt their guiding style during digitally mediated collaborative learning and demonstrate a quali-quantitative method for analysing these dynamics | Two WhatsApp learning groups in a master's-level E-learning Psychology course; 6 students and 4 academic tutors were included in the analysed groups; thematic content analysis combined with Social Network Analysis | Tutor guidance shifted between directive and supportive styles according to group development and situational needs. Directive tutoring was associated with task structure, goals, organization, and instrumental guidance, while supportive tutoring was associated more strongly with relational and collaborative functions | Small sample and dataset; WhatsApp-based collaborative higher-education context; not an AI, LLM, embodied-agent, or XR study | Provides direct evidence that “directive” and “supportive” are established tutoring-style terms and shows that tutoring style can adapt according to learner/group needs | Use the paper as terminology and design evidence for Directive and Supportive interaction styles, and as conceptual evidence that flexible movement between styles can be considered an adaptive tutoring response | RQ1, RQ3 | Read / Verified |
| P03 | Budé et al. (2009), *The effect of directive tutor guidance in problem-based learning of statistics on students’ perceptions and achievement* | Human tutoring / directive guidance / problem-based learning | Investigate the effects of additional directive tutor guidance in problem-based learning of statistics on students’ perceptions and academic achievement | Quasi-experimental field study in a bachelor statistics course; 206 students across 24 tutorial groups; 102 students in the guided condition and 104 in the control condition | Students in the directive-guidance condition evaluated the course, tutorial discussions, and tutor guidance more positively. Final-exam achievement was higher in the guided condition, although the difference was only marginally statistically significant | Conducted in statistics PBL with human tutors; tutor behaviour was not directly observed; the study could not determine which students benefited most; not an AI, LLM, pedagogical-agent, or XR study | Provides direct empirical evidence and a concrete operational description of “directive tutor guidance,” including predetermined guiding questions, structured sequencing, redirection, and step-by-step guidance | Use as a primary terminology and design source for the Directive interaction style, particularly for structured guidance, ordered questioning, keeping learners on relevant topics, and guiding reasoning without simply providing answers | RQ1, RQ3 | Read / Verified |
| P04 | Favero, L., Pérez-Ortiz, J. A., Käser, T., & Oliver, N. (2024), *Enhancing Critical Thinking in Education by means of a Socratic Chatbot* | LLM-based educational chatbot / Socratic questioning / critical thinking | Design and evaluate an LLM-based Socratic tutor intended to foster critical thinking and reflection by guiding learners through Socratic questioning rather than providing immediate answers | Open-source Llama2 7B and 13B models were fine-tuned using a subset of the SocratiQ dataset and prompt-tuned for Socratic tutoring. Evaluation used LLM-based simulated learners on five Theory of Knowledge questions, comparing Socratic tutors with basic and random non-Socratic tutors across synthetic tutoring dialogues | The Socratic tutor was designed to ask structured, context-sensitive and probing questions that encourage learners to clarify ideas, examine assumptions, consider reasons and evidence, explore implications, and consider alternative viewpoints. In the simulated evaluation, the Socratic tutors outperformed the non-Socratic tutors across the reported evaluation metrics, with statistically significant differences (p < 0.001) | Evaluation used LLM-based simulated learners rather than human students; the learning context was limited to Theory of Knowledge questions; prompt design presented challenges; the study did not involve an embodied pedagogical agent or XR environment; human-student evaluation and learner-model-based adaptation were left for future work | Provides direct terminology, design, and implementation evidence for a Socratic interaction style in an LLM-based educational tutor and offers concrete conversational behaviours that closely match the intended Socratic style of the proposed AI learning companion | Use as a primary implementation-oriented source for the Socratic interaction style: guide the learner through short, context-sensitive probing questions; clarify ideas; challenge assumptions; probe reasons and evidence; explore implications and alternative viewpoints; and promote reflection rather than immediately providing complete answers | RQ1, RQ3 | Read / Verified |
| P05 | Geris, A., & Alce, G. (2026), *Real-Time Voice-Based LLM Integration for XR Tutoring: A Prototype Implementation* | XR tutoring / real-time LLM integration / voice interaction | Design and demonstrate a lightweight architecture for integrating a real-time LLM-based tutor directly into an XR learning environment and examine its technical feasibility for low-latency, context-sensitive instructional feedback | Unity 2022.3 prototype using the XR Interaction Toolkit and Meta Quest 3; GPT-4o Realtime API connected through a persistent WebSocket; demonstrated through a structured block-based programming task; ten sessions with forty voice interactions were used to examine latency, response duration, and API cost | Direct integration of GPT-4o Realtime into Unity enabled low-latency bidirectional voice interaction without separate STT and TTS modules. The prototype achieved sub-500 ms latency for most interactions and sub-250 ms latency after the first turn. Prompt-engineered feedback became shorter as users progressed, demonstrating technically adaptive and task-sensitive verbal guidance. The study demonstrates the practical feasibility of real-time LLM tutoring within XR | The prototype was limited to a predefined structured programming task and controlled technical sessions; it was not tested across varied tasks, platforms, or user populations. No user study evaluated usability, instructional impact, learning outcomes, or learner experience. The system also intentionally minimized avatar embodiment and focused primarily on task correctness and technical responsiveness rather than broader educational dialogue | Provides direct technical evidence that an LLM can be integrated into a Unity-based XR learning environment for real-time educational interaction. It is especially relevant to the implementation of the proposed AI learning companion and also highlights an opportunity to move beyond task-specific evaluation toward an embodied companion supporting broader educational dialogue and learner experience | Use as a primary technical and implementation-oriented source for XR–LLM integration. Its Unity, XR Interaction Toolkit, Meta Quest, real-time API, prompt configuration, interaction loop, and logging approach can inform the architecture of the prototype. Also use its limitations to justify evaluating usability, perceived learning support, and educational interaction rather than technical latency alone | RQ1, RQ2 | Read / Verified |
| P06 | Hemminki-Reijonen, U., Hassan, N. M. A. M., Huotilainen, M., Koivisto, J.-M., & Cowley, B. U. (2025), *Design of Generative AI-Powered Pedagogy for Virtual Reality Environments in Higher Education* | Generative AI / intelligent virtual reality / pedagogical characters / learning companion | Investigate educators’ needs concerning GAI and VR in education and develop pedagogically designed GAI-powered characters for an immersive VR learning environment | Qualitative descriptive research with two phases: Needs Analysis and Pedagogical Design. Needs were gathered from 66 educators through university-teacher interviews and an open call for educational ideas. The resulting pedagogical design was implemented conceptually through two GAI-powered characters in a sustainability IVR environment and iteratively evaluated with domain experts | Educators identified roles for AI as a character, including a learning companion, and opportunities for emerging technologies to support critical thinking, clarification of complex concepts, personalized learning, accessibility, and real-world connections. Two pedagogical GAI characters were designed with distinct roles. Madida was designed as a supportive learning companion, with behaviour shaped through prompt engineering. Expert evaluation suggested that the designed characters addressed 9 of 12 identified educator needs | The work focused on pedagogical design and domain-expert evaluation rather than a learner-centred experimental evaluation of learning outcomes or user experience. The characters were designed for a specific sustainability-learning context, and several identified educator needs remained unmet. Further refinement and learner-focused research are needed | Provides strong and direct evidence for the central concept of an AI learning companion embodied within an immersive learning environment. It also supports designing AI behaviour through explicit pedagogical roles and prompt engineering, and connects AI companionship with guidance, questioning, encouragement, conceptual understanding, and personalized learning | Use as a primary pedagogical-design source for the AI learning companion. Use its role-based prompt-engineering approach to support defining the companion’s educational behaviour rather than treating it as a general-purpose chatbot. Its learning-companion concept also strengthens the rationale for Supportive and question-based interaction and for investigating how different pedagogical behaviours can support learners in XR | RQ1, RQ2, RQ3 | Read / Verified |
---

## P07 — Lee & Rew (2025)

### Reference
Lee, J., & Rew, J. (2025). *Memory-Augmented Large Language Model for Enhanced Chatbot Services in University Learning Management Systems*. Applied Sciences, 15, 9775.

### Research Focus
Memory-augmented LLM-based chatbot for university Learning Management System (LMS) support, with a focus on maintaining contextual continuity and user-specific information across multi-turn conversations.

### Research Context
University LMS chatbot / educational support environment.

This study is not an XR study.

### Problem Addressed
The authors identify a limitation of conventional educational chatbots that process interactions independently without sufficiently retaining previous conversational information.

This can reduce contextual continuity when users ask follow-up questions that depend on earlier dialogue.

The study therefore investigates whether incorporating a memory module can improve multi-turn conversational support in a university LMS chatbot.

### Proposed System
The authors developed a memory-augmented LLM chatbot framework combining:

- retrieval-augmented generation (RAG),
- a two-stage confidence check,
- LLM-based re-ranking,
- short-term memory,
- long-term memory,
- temporal event memory, and
- LLM-based response generation.

The RAG component retrieves relevant university LMS information, while the memory module maintains information from previous interactions.

### Memory Architecture

#### Short-Term Memory
Short-term memory represents recent conversational context.

The system extracts and summarizes important information from recent interactions, including:

- intent,
- entities, and
- facts.

This is intended to preserve relevant recent context without relying only on the complete raw dialogue history.

#### Long-Term Memory
Long-term memory maintains accumulated user-specific information across interactions.

It can contain information such as:

- interests,
- preferences,
- entities, and
- facts.

The system selectively updates this memory using information extracted from interactions.

#### Temporal Event Memory
Temporal event memory integrates short-term and long-term information and maintains a chronological representation of important updates.

It is used to help synchronize memory information and manage changes or potential conflicts in user-related context over time.

### Role of Memory in Response Generation
The memory module is not used only as stored history.

Relevant memory information is incorporated into the response-generation process so that the LLM can use previous conversational and user-specific context when generating a new response.

This allows follow-up questions to be interpreted with reference to earlier dialogue.

### Dataset
The study used university LMS-related data derived from official FAQ data and historical chatbot/support interactions.

The authors report processing 44,976 raw records into 2,435 question-answer pairs for the final dataset.

The implementation and evaluation were primarily conducted in Korean.

### Evaluation
The memory module was evaluated by comparing:

- a chatbot configuration without the memory module, and
- a chatbot configuration with the memory module.

The evaluation included multi-turn LMS-related conversations.

The authors used:

- qualitative comparison,
- BERTScore,
- LLM-as-a-Judge evaluation, and
- a user study.

The user study involved 30 university students, with each participant interacting with both chatbot configurations.

### Main Quantitative Results

#### BERTScore F1
Without memory:

`0.8012 ± 0.0330`

With memory:

`0.8154 ± 0.0277`

#### LLM-as-a-Judge
The memory-augmented configuration showed higher scores for:

- contextual consistency,
- memory utilization, and
- overall coherence.

Reported results included:

- Contextual consistency: 3.20 → 4.07
- Memory utilization: 1.97 → 4.00
- Overall coherence: 3.37 → 4.03

These differences were reported as statistically significant at `p < 0.01`.

The improvements in response relevance and helpfulness were small and were not statistically significant.

### User Study Results
The memory-augmented chatbot received higher participant ratings across all five reported criteria:

- Usefulness: 3.17 → 3.90
- Reliability: 3.13 → 3.83
- Clarity: 3.37 → 3.97
- Consistency: 3.20 → 3.80
- Overall satisfaction: 3.30 → 3.90

The authors report statistically significant differences at `p < 0.01` for these user-study criteria.

### Key Findings
The study provides evidence that incorporating conversational memory can improve higher-level multi-turn dialogue qualities in the evaluated LMS chatbot.

In particular, the memory-augmented configuration showed improvements in contextual consistency, memory utilization, and overall coherence.

The qualitative analysis also showed that the memory-enabled chatbot could reference previous interactions and reduce repetitive generic explanations in follow-up dialogue.

However, the results should not be interpreted as showing that memory improved every response-quality dimension. Response relevance and helpfulness in the LLM-as-a-Judge evaluation showed only small, non-significant differences.

### Limitations
Important limitations include:

- the system was designed specifically for a university LMS context,
- the implementation and evaluation were primarily Korean-language based,
- the user study involved 30 university students,
- the system combines memory with a larger RAG and confidence-check architecture,
- memory handling was not perfect for all long-range dependencies or changes in user intent, and
- the study does not evaluate an XR learning environment or embodied AI companion.

The authors also identify privacy as an important consideration because memory-augmented systems may retain user-specific information. Their framework anonymizes user identifiers before storage or use.

### Relevance to This Thesis
This paper is relevant to the conversational-context component of the XR AI Learning Companion.

The current prototype can display previous learner-companion turns, but visible conversation history alone does not provide those previous turns to the LLM.

P07 provides evidence from an educational chatbot context that retaining and using previous conversational information can support contextual continuity and coherence in multi-turn dialogue.

This supports the rationale for introducing conversational context into the prototype.

However, the thesis does not need to reproduce the complete P07 architecture.

The proposed XR prototype can initially use a simpler conversational-context mechanism in which relevant previous learner and companion turns from the current chat are provided to the LLM.

The implementation should therefore be described as informed by the importance of conversational context identified in the literature, rather than as a direct reproduction of the short-term, long-term, and temporal memory architecture used in P07.

### Evidence Type for Thesis
**Literature-supported design rationale:**

Previous conversational information can be relevant for maintaining contextual continuity and coherence in multi-turn educational dialogue.

**Researcher / implementation decision:**

The specific mechanism used to provide conversational context in the XR prototype, including how many previous turns are retained and how they are represented, will be determined according to the scope and technical requirements of this prototype.

### Mapping to Thesis
- **RQ1:** Relevant to designing meaningful multi-turn learner-companion interaction.
- **RQ2:** Relevant indirectly because conversational continuity may influence perceived usability and interaction quality, but P07 does not evaluate the XR learner experience.
- **RQ3:** Relevant as a technical/design consideration for implementing conversational educational interaction, but not direct evidence about Supportive, Directive, or Socratic styles.

### Overall Use in Thesis
**Primary use:** Conversational context / memory rationale.

**Secondary use:** Multi-turn educational chatbot design, context-aware interaction, and privacy considerations.

**Not evidence for:** XR effectiveness, embodied-avatar effectiveness, or the effectiveness of the three planned educational interaction styles.
