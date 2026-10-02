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
## SQLite Implementation

The database is initialized in a separate backend module named `database.js`.

The implementation uses the `better-sqlite3` package:

    const Database = require("better-sqlite3");
    const path = require("path");

    const databasePath = path.join(__dirname, "xr-learning-companion.db");
    const db = new Database(databasePath);

The database file is stored locally in the backend directory as:

    xr-learning-companion.db

Keeping the database initialization in a separate module separates the persistence layer from the main API route logic and allows the same database connection to be imported by the backend.

### Foreign-Key Support

Foreign-key relationships are explicitly enabled:

    db.pragma("foreign_keys = ON");

This allows relationships between participants, chats, and messages to be enforced by SQLite.

For example, each chat references a participant:

    FOREIGN KEY (participant_id)
        REFERENCES participants(id)

Each message also references the chat to which it belongs:

    FOREIGN KEY (chat_id)
        REFERENCES chats(id)
        ON DELETE CASCADE

`ON DELETE CASCADE` means that if a chat is deleted, the messages belonging to that chat are automatically deleted as well. This prevents message records from remaining without an associated conversation.

### Automatic Database Initialization

The tables are created using:

    CREATE TABLE IF NOT EXISTS ...

This allows the backend to initialize the required database structure when it starts without recreating tables that already exist.

The database module finally exports the initialized connection:

    module.exports = db;

The backend can therefore use the same database connection when storing learner and assistant interactions.
## Storing Conversation Messages in the Backend

Persistent storage is integrated into the `/ask` backend route. Each request contains a participant ID, chat ID, interaction information, and the current conversation messages.

Before storing a message, the backend ensures that the participant exists:

    db.prepare(`
        INSERT OR IGNORE INTO participants (id)
        VALUES (?)
    `).run(participantId);

It then ensures that the current chat exists and is associated with that participant:

    db.prepare(`
        INSERT OR IGNORE INTO chats (id, participant_id)
        VALUES (?, ?)
    `).run(chatId, participantId);

`INSERT OR IGNORE` is used because the same participant and chat can appear across multiple turns of the same conversation. Existing records therefore do not need to be recreated for every message.

### Storing the Learner Message

The Unity client sends the current multi-turn conversation history in the `messages` array. Because previous turns may already have been stored, the backend extracts only the latest learner message:

    const latestUserMessage = messages[messages.length - 1];

The latest learner message is then inserted into the `messages` table:

    db.prepare(`
        INSERT INTO messages (
            chat_id,
            role,
            content,
            interaction_style
        )
        VALUES (?, ?, ?, ?)
    `).run(
        chatId,
        "user",
        latestUserMessage.content,
        null
    );

The learner message uses the role `user`. Its `interaction_style` is stored as `null` because the pedagogical style describes the behaviour used to generate the AI response rather than the learner's own message.

### Storing the AI Response

After the LLM generates a response, the backend stores it separately:

    db.prepare(`
        INSERT INTO messages (
            chat_id,
            role,
            content,
            interaction_style
        )
        VALUES (?, ?, ?, ?)
    `).run(
        chatId,
        "assistant",
        response.output_text,
        activeStyle
    );

For an assistant message, `interaction_style` records the pedagogical style that was active when the response was generated.

This creates an alternating persistent interaction record:

    Learner message
        ↓
    AI response + interaction style
        ↓
    Next learner message
        ↓
    Next AI response + interaction style

A key implementation decision was to store only the latest learner message from each request rather than inserting the entire `messages` array again. The complete array is needed as live conversational context for the LLM, but storing the entire array on every request would duplicate earlier messages in the database.
## Testing and Verification

The persistent conversation storage was tested by running multiple learner–AI interactions through the prototype and inspecting the SQLite database using DB Browser for SQLite.

The verification confirmed that:

- participant and chat records were created successfully;
- learner messages were stored with the `user` role;
- AI responses were stored with the `assistant` role;
- learner and assistant messages appeared in the correct conversational order;
- the active interaction style was stored with the corresponding assistant response;
- previous conversation turns were not duplicated when the full conversational context was sent to the backend again.

The stored records were also used to inspect complete interaction sequences during the validation of the pedagogical interaction styles. This confirmed that the database could provide a persistent dialogue record for later prototype evaluation and analysis.
## Limitations and Current Status

Persistent Conversation Storage V1 is functional, but it currently represents an initial prototype implementation.

Current limitations include:

- `participantId` and `chatId` are currently temporary fixed identifiers used for development and infrastructure testing rather than dynamically generated research participant and conversation identifiers.
- The database stores conversations persistently, but previous chats are not yet loaded from the database back into the XR interface.
- A dedicated chat-history interface and a `New Chat` workflow have not yet been implemented.
- The `updated_at` field exists in the `chats` table but is not currently updated when new messages are added.
- `interaction_style` is stored for assistant responses, while learner messages contain a `null` value because the style describes the AI's pedagogical behaviour.
- The current database schema records the interaction style but does not yet separately record whether the interaction was performed in Manual or Adaptive mode.
- Research-related data management decisions such as participant assignment, retention, consent, and export procedures will need to be finalized before formal user evaluation.

### Current Status

Persistent Conversation Storage V1 is working successfully.

The current prototype can persist:

Participant
→ Chat
→ Learner message
→ AI response
→ Interaction style

This implementation provides the storage foundation required for later interaction analysis while keeping persistent research data separate from the live conversational context used by the LLM.
## Related Code Snapshots

The implementation associated with this iteration is preserved in the following backend code snapshots:

- `code-snapshots/backend-javascript/code-05-sqlite-database-initialization.js`
  - SQLite database initialization, table structure, and foreign-key relationships.

- `code-snapshots/backend-javascript/code-06-persistent-conversation-storage.js`
  - Backend logic for storing participant, chat, learner-message, and AI-response records.
