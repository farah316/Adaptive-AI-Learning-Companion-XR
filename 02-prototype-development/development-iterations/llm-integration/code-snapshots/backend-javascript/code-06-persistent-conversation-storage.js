// Persistent Conversation Storage V1
// Snapshot of the backend database-storage implementation.

// Ensure participant exists
db.prepare(`
    INSERT OR IGNORE INTO participants (id)
    VALUES (?)
`).run(participantId);

// Ensure chat exists
db.prepare(`
    INSERT OR IGNORE INTO chats (id, participant_id)
    VALUES (?, ?)
`).run(chatId, participantId);

// Get the latest learner message
const latestUserMessage = messages[messages.length - 1];

// Save the latest learner message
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

// The LLM response is generated here.

// Save the AI response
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
