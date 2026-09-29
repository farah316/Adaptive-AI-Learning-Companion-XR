# Prototype Development Log

This document records the iterative development of the XR prototype for the master's thesis project:

**Designing and Evaluating an Adaptive LLM-Based AI Learning Companion in XR Learning Environments**

---

## 2 September 2026 - Initial XR Learning Environment Development

### Objective

The objective of this development session was to establish an initial physical learning space for the XR prototype in Unity and prepare the environment for the later integration of an embodied AI learning companion.

### Development Progress

The following elements were created and configured in Unity:

- Created the initial XR learning environment scene.
- Configured the environment floor and a dedicated learning-area rug.
- Constructed a pavilion-style learning space using simple Unity primitives.
- Added structural pavilion elements, including:
  - front and back columns,
  - supporting beams,
  - roof framing,
  - roof sections,
  - roof trim.
- Modified the roof design to include a central opening, allowing the virtual sky/environment to remain visible from inside the learning space.
- Created an inner ceiling/roof structure and experimented with materials to visually distinguish different architectural elements.
- Created a dedicated platform for the future AI learning companion.
- Added a temporary capsule-based placeholder representing the approximate future position of the embodied AI companion.
- Continued adjusting pavilion dimensions and column positions to improve alignment with the learning area.
- Tested the scene from the approximate learner viewpoint to identify spatial and alignment issues.

### XR Setup Status

The project currently uses an XR Origin (XR Rig) as the learner's XR reference point.

The basic Unity-to-Meta Quest development pipeline has already been established, and Android builds of the XR project can be successfully generated.

### Current Prototype Structure

The current scene contains the main spatial components required for the next stage of development:

1. Learner XR area
2. Pavilion-style learning space
3. Open-roof visual design
4. Dedicated AI companion location
5. Temporary AI companion placeholder

### Design Rationale

The environment is intentionally being kept relatively simple at this stage. The purpose is not to create a highly detailed virtual world, but to establish a controlled and understandable XR learning space in which interaction with an AI learning companion can later be implemented and evaluated.

The central roof opening was introduced to make the learning space feel less enclosed while retaining a visually identifiable learning area.

The AI companion platform provides a consistent spatial location for the future embodied companion and can later support avatar placement and learner-companion interaction.

### Current Issues / Refinement

The pavilion structure is still being refined. In particular:

- Some pavilion column positions require further alignment with the learning-area boundaries.
- Final dimensions and visual proportions are not yet fixed.
- Materials and visual appearance may be refined later.
- The capsule is only a temporary placeholder and does not represent the final AI companion/avatar.

### Next Development Steps

Planned technical work includes:

- Finalize the basic pavilion geometry and alignment.
- Verify the environment inside the Meta Quest headset.
- Refine the learner starting position and viewing direction.
- Replace the temporary AI companion placeholder with an appropriate avatar.
- Establish the basic architecture for learner-to-AI interaction.
- Investigate LLM integration for conversational interaction.
- Investigate voice input/output options for more natural interaction in XR.

### Parallel Research Activity

Prototype development is being conducted in parallel with the literature review.

Current literature work focuses on establishing evidence for the pedagogical interaction styles considered for the AI learning companion, including Supportive, Directive, and Socratic interaction, as well as broader literature concerning pedagogical agents, adaptive tutoring, LLM-based educational interaction, and XR learning environments.

Design decisions will be progressively connected to evidence from the literature as the review develops.

---

## 19-22 September 2026 - Dynamic LLM Interaction, Conversation Interface, and Base Prompt Engineering

### Objective

The objective of this development period was to move the prototype from initial LLM configuration toward a functional text-based AI Learning Companion.

The main goals were to establish dynamic learner-to-LLM communication, verify text interaction in the XR interface, improve conversation presentation, and introduce initial prompt-based behavioural control.

### Development Progress

The following functionality was implemented and tested:

- Established dynamic communication between Unity and an LLM through a Node.js backend.
- Connected the learner's TMP Question Input and Send button to the LLM interaction pipeline.
- Enabled dynamically entered learner questions rather than hard-coded test questions.
- Returned generated LLM responses to the Unity Conversation Panel.
- Verified Meta Quest system keyboard input with the Question Input field.
- Confirmed that the Conversation Panel could still be grabbed and moved using the Quest controller.
- Modified the conversation display so that multiple learner-companion turns remain visible during the current session.
- Added a Scroll View for accumulated conversation content.
- Configured dynamic vertical content sizing and scrolling.
- Verified that the Question Input and Send button remain accessible while conversation content is scrolled.
- Created a separate backend prompt configuration in `prompts/basePrompt.js`.
- Implemented Base Prompt Version 1.
- Connected the base prompt to the backend LLM request.
- Tested the base prompt using questions from multiple learning topics.

### Current Interaction Pipeline

The current text-based interaction follows:

`Learner -> Question Input -> Unity -> Node.js Backend -> LLM -> Backend -> Unity -> Conversation Panel`

The learner's question is entered dynamically through the interface.

The backend handles communication with the LLM, while Unity manages the XR interaction and presentation layer.

### Backend Architecture

A Node.js backend was introduced between Unity and the LLM service.

This separates the XR client from the permanent API credential and provides a backend layer that can later support:

- prompt management,
- conversational context,
- session management,
- persistent chat history,
- interaction logging, and
- educational interaction modes.

During Unity Editor development, the current backend endpoint is:

`http://localhost:3000/ask`

This configuration works on the development computer but is not yet the final configuration for direct Meta Quest communication.

### Conversation Accumulation and Scrolling

The initial dynamic implementation replaced the previous visible response whenever a new question was submitted.

This behaviour was modified so that multiple learner-companion turns remain visible during the current session.

As the amount of conversation text increased, a Scroll View was introduced.

The conversation content can now grow vertically while the visible conversation area remains constrained inside the Conversation Panel.

Testing confirmed that:

- multiple conversation turns remain visible,
- vertical scrolling works,
- conversation text remains inside the intended area, and
- the Question Input and Send button remain accessible.

### Important Conversation Limitation

The current accumulated conversation represents **visible interface history**.

The previous turns are not yet equivalent to conversational context available to the LLM.

Therefore, the system should not yet be described as having full conversational memory.

Implementing actual conversational context is the next technical priority.

### Base Prompt Engineering Version 1

A separate prompt configuration file was created:

`prompts/basePrompt.js`

The initial base prompt instructs the AI Learning Companion to:

- answer learner questions directly,
- use simple and learner-friendly language,
- remain concise by default,
- normally use approximately 2 to 4 short sentences,
- provide additional detail when required,
- support questions from different learning domains, and
- maintain a learning-focused interaction.

The Base Prompt does not yet implement the Supportive, Directive, or Socratic interaction styles.

These will be developed separately.

### Prompt Design Rationale

The initial response-length guidance was introduced because unrestricted LLM responses could become unnecessarily long for the XR Conversation Panel.

The 2-to-4-sentence guideline is currently treated as a **researcher/UX design choice** rather than a literature-derived pedagogical requirement.

It may be refined through further development testing, pilot testing, and learner feedback.

Separating prompt configuration from the Unity code and backend request logic also makes future interaction-style prompts easier to modify, test, compare, and document.

### Base Prompt Validation

Base Prompt Version 1 was tested using questions about:

- machine learning,
- photosynthesis, and
- climate change.

The tests included both relatively simple explanatory questions and a more complex multi-part question.

During these development tests, the companion produced concise and educational responses across the different topics.

These results represent prototype-development testing only and should not be interpreted as evidence of improved learning outcomes or learner preference.

### Current Working State

At the end of this development period, the prototype supports:

- XR Conversation Panel interaction,
- Meta Quest system keyboard input,
- dynamic learner questions,
- Unity-to-backend communication,
- backend-to-LLM communication,
- dynamically generated responses,
- visible in-session conversation accumulation,
- vertical conversation scrolling,
- separate base-prompt configuration, and
- initial prompt-controlled learning-focused response behaviour.

### Current Limitations

The following functionality is not yet implemented:

- full previous-turn conversational context for the LLM,
- persistent conversation storage,
- New Chat functionality,
- multiple saved chats,
- separate user or participant histories,
- Supportive interaction mode,
- Directive interaction mode,
- Socratic interaction mode,
- direct Quest-to-backend LLM communication,
- voice interaction, and
- avatar speech/response synchronization.

### Documentation

Detailed development records for this period are preserved in:

- the 19-22 September dynamic LLM, conversation, scrolling, and prompt-engineering development record,
- LLM Integration Iteration 03 - Dynamic LLM Backend Integration,
- LLM Integration Iteration 04 - Conversation Accumulation and Scrolling, and
- LLM Integration Iteration 05 - Base Prompt Engineering Version 1.

### Next Development Steps

The immediate next priority is to implement actual conversational context so that previous dialogue can influence later LLM responses within the same chat.

After this, planned development includes:

- New Chat functionality,
- persistent chat/session storage,
- multiple chats per user or participant,
- visible chat-history navigation,
- Supportive, Directive, and Socratic prompt configurations,
- direct Quest-to-backend testing,
- voice interaction, and
- later avatar speech and conversational behaviour.
---

## 26 September 2026 - Conversational Context V1

### Objective

The objective of this development session was to extend the AI Learning Companion from isolated question-response interaction to basic multi-turn dialogue.

The main goal was to allow the LLM to use previous learner-companion turns when interpreting and responding to follow-up questions within the same active conversation session.
### Development Progress

The following functionality was implemented and tested:

- Added structured conversational context to the Unity application.
- Introduced `contextMessages` to store learner and companion turns separately from the visible conversation history.
- Updated the Unity request structure to send multiple conversation messages to the backend.
- Updated the Node.js backend to receive and validate the conversation-message list.
- Provided previous learner-companion turns to the LLM together with the existing base prompt.
- Added each successful companion response back into the conversational context for subsequent interactions.
- Preserved the existing visible conversation accumulation and scrolling behaviour.
- Successfully tested a context-dependent follow-up interaction.
### Validation Test and Result

Conversational context was validated using a two-turn interaction.

The learner first asked:

**"What is machine learning?"**

After receiving an explanation, the learner asked:

**"Can you explain that more simply?"**

The second question did not explicitly repeat the topic. The companion correctly interpreted the reference to the previous machine-learning explanation and generated a simpler response.

This confirmed that previous dialogue was being used as conversational context by the LLM rather than only being displayed in the Conversation Panel.

**Result: Conversational Context V1 successfully implemented and validated.**
### Design and Research Rationale

Conversational context was introduced to support coherent multi-turn interaction between the learner and the AI Learning Companion.

Literature on memory-augmented educational LLM systems indicates that previous conversational information can support contextual continuity and coherence across multiple dialogue turns.

The current implementation is intentionally simplified for the scope of the XR prototype. It maintains previous learner-companion turns within the active session rather than implementing a complete long-term memory architecture.

The use of `contextMessages` for this same-session context is a technical implementation decision for the prototype.
### Current State and Next Development

The prototype now supports basic same-session multi-turn conversational context in addition to the existing text-based XR interaction.

The next development priority is to implement and test the three educational interaction styles:

- Supportive
- Directive
- Socratic

Further development will then consider off-topic question handling, voice interaction, basic learner guidance, and preparation for an initial formative student test.

Persistent conversation storage, multiple saved chats, and cross-session learner memory remain separate future development possibilities.
