# Iteration 10 – Persistent Conversation Storage V1

## Objective

The objective of this iteration was to add persistent storage for learner–AI interactions.

Until this stage, the system maintained conversation context during the active session so that the LLM could understand previous learner and assistant turns. However, those interactions were not stored persistently for later inspection or analysis.

This iteration introduced a local SQLite database connected to the Node.js backend. The database stores participants, conversation sessions, and individual messages generated during interaction with the AI Learning Companion.

The main goals were to:

- preserve learner and assistant messages beyond the active conversation session;
- associate messages with a specific participant and chat;
- record the pedagogical interaction style used for assistant responses;
- create a structured foundation for later interaction analysis and evaluation;
- keep persistent storage separate from the live conversation context sent to the LLM.
  
## Design Decision: Why Persistent Storage Was Added

The earlier conversational context implementation allowed the AI Learning Companion to maintain continuity across multiple turns. However, the context existed only as part of the active conversation flow and was primarily used as input to the LLM.

For the thesis evaluation, I also need a persistent record of the interactions so that conversations can later be inspected and analyzed. Therefore, persistent conversation storage was introduced as a separate backend responsibility.

The two mechanisms serve different purposes:

- **Conversation context:** keeps the recent user and assistant messages available to the LLM so that it can understand and continue the current dialogue.
- **Persistent storage:** saves interaction data in a database so that it remains available after the active conversation and can later support research analysis.

SQLite was selected for this first implementation because the prototype currently requires lightweight local structured storage and does not require a separate database server.

## Database Architecture

The persistent storage layer uses three main SQLite tables:

### 1. Participants

The `participants` table represents individual participants who interact with the prototype.

Main fields:

- `id` – unique participant identifier;
- `created_at` – timestamp indicating when the participant record was created.

### 2. Chats

The `chats` table represents individual conversation sessions.

Main fields:

- `id` – unique chat identifier;
- `participant_id` – connects the chat to a participant;
- `title` – optional conversation title;
- `created_at` – timestamp for chat creation;
- `updated_at` – timestamp for later chat updates.

This structure allows one participant to have multiple conversation sessions.

### 3. Messages

The `messages` table stores the individual learner and AI messages belonging to a conversation.

Main fields:

- `id` – automatically generated message identifier;
- `chat_id` – connects the message to its conversation;
- `role` – identifies whether the message was sent by the `user` or `assistant`;
- `content` – stores the actual message text;
- `interaction_style` – records the pedagogical interaction style associated with an assistant response;
- `created_at` – timestamp for when the message was stored.

The relationship can be summarized as:

Participant
→ Chat
→ Messages

This separation was used because participant information, conversation sessions, and individual dialogue turns represent different types of data and may later need to be analyzed independently.
