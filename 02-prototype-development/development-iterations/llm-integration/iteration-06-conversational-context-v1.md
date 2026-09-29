# Iteration 06 – Conversational Context V1

## Objective

The objective of this iteration was to enable the AI Learning Companion to understand follow-up questions based on previous learner-companion turns within the same conversation session.

Previously, earlier messages remained visible in the Conversation Panel, but only the learner's latest question was sent to the LLM. Therefore, visible conversation history did not provide actual conversational context to the model.
## Previous Behaviour

The Unity application stored previous dialogue in a `conversationHistory` string. This allowed the learner to see earlier questions and responses in the Conversation Panel.

However, the backend received only the learner's current question. The previous dialogue was visible to the learner, but it was not being used as conversational context by the LLM.

This created an important distinction:

- **Visible conversation history:** allows the learner to review previous dialogue.
- **Conversational context:** allows the LLM to use previous dialogue when generating the next response.
## Design Decision

A separate conversational context structure was introduced so that previous dialogue could be provided to the LLM.

Two forms of conversation data are now maintained in Unity:

- **`conversationHistory`** stores the dialogue displayed in the XR Conversation Panel.
- **`contextMessages`** stores structured learner and companion turns that are sent to the LLM as conversational context.

Keeping these two forms separate allows the visible interface and the LLM context to serve different purposes.
## Updated Interaction Flow

The conversational flow was updated so that previous turns are included when a new learner question is sent to the LLM.

The process is:

1. The learner submits a question in the XR Conversation Panel.
2. Unity adds the learner's message to `contextMessages`.
3. Unity sends the conversation messages to the backend.
4. The backend sends the conversational context to the LLM together with the base prompt.
5. The LLM generates a response using the available conversation context.
6. The response is returned to Unity and displayed in the Conversation Panel.
7. Unity adds the companion's response to `contextMessages` for the next interaction.
## Unity Implementation

`LLMManager.cs` was updated to maintain structured conversational context in addition to the visible conversation history.

A `ChatMessage` structure stores each conversational turn using a `role` and `content`. The roles identify whether the message comes from the learner (`user`) or the AI companion (`assistant`).

A `contextMessages` list maintains these structured turns during the active session.

The request structure was also changed from sending a single question to sending the list of conversation messages to the backend.

After a successful response, the companion's answer is added to `contextMessages`, making it available as context for the learner's next question.
## Backend Implementation

The Node.js backend was updated to receive a list of conversation messages instead of only the learner's latest question.

The backend validates that the message list is available and then sends the conversational context to the LLM together with the existing base prompt.

This maintains a clear separation of responsibilities:

- **Unity / C#:** manages XR interaction, UI, and the current conversation state.
- **Node.js backend:** manages communication with the external LLM service.
- **Prompt files:** define the behaviour of the AI Learning Companion.

The backend remains supporting technical infrastructure rather than the main research contribution.
## Validation Test

Conversational context was tested using a two-turn interaction in the prototype.

**Turn 1**

Learner: "What is machine learning?"

The companion generated an explanation of machine learning.

**Turn 2**

Learner: "Can you explain that more simply?"

The second question did not explicitly mention machine learning. However, the companion correctly interpreted "that" as referring to the previous explanation and provided a simpler explanation of machine learning.

This confirmed that previous learner-companion turns were being used as conversational context rather than only being displayed as visible history.
## Research and Design Rationale

Conversational context was introduced to support coherent multi-turn interaction between the learner and the AI Learning Companion.

Lee and Rew (2025) showed that using previous conversational information in an educational LLM system can support contextual continuity and coherence across multiple dialogue turns.

Based on this literature, conversational context was incorporated into the prototype. However, the current implementation is intentionally simplified for the scope of the XR prototype and does not reproduce the paper's full memory architecture.

The specific use of `contextMessages` to maintain same-session dialogue is a technical implementation decision for this prototype.
## Current Limitations

The current conversational context exists only during the active application session.

At this stage, the prototype does not yet provide:

- Persistent conversation storage
- Loading previous conversations
- Multiple chat sessions
- Cross-session learner memory
- Long-term learner profiles

These capabilities are separate from the current same-session conversational context and may be considered in later development if required.
## Result and Status

**Conversational Context V1: Completed**

The prototype can now support basic context-dependent follow-up questions within the same conversation session.

This development moves the AI Learning Companion from isolated question-response interactions toward multi-turn learner-companion dialogue.

### Next Development

The next phase will focus on implementing and testing the three educational interaction styles:

1. Supportive
2. Directive
3. Socratic

These interaction styles will build on the existing base prompt and conversational-context architecture.
