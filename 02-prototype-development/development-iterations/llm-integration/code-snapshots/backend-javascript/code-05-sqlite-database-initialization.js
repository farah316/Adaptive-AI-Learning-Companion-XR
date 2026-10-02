const Database = require("better-sqlite3");
const path = require("path");

const databasePath = path.join(__dirname, "xr-learning-companion.db");

const db = new Database(databasePath);

// Enable foreign-key relationships
db.pragma("foreign_keys = ON");

// Participant identities are pseudonymous for research use
db.exec(`
    CREATE TABLE IF NOT EXISTS participants (
        id TEXT PRIMARY KEY,
        created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
    );

    CREATE TABLE IF NOT EXISTS chats (
        id TEXT PRIMARY KEY,
        participant_id TEXT NOT NULL,
        title TEXT,
        created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
        updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,

        FOREIGN KEY (participant_id)
            REFERENCES participants(id)
    );

    CREATE TABLE IF NOT EXISTS messages (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        chat_id TEXT NOT NULL,
        role TEXT NOT NULL,
        content TEXT NOT NULL,
        interaction_style TEXT,
        created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,

        FOREIGN KEY (chat_id)
            REFERENCES chats(id)
            ON DELETE CASCADE
    );
`);

console.log(
    "Conversation database initialized:",
    databasePath
);

module.exports = db;
