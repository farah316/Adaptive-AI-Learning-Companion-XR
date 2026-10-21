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
    name TEXT,
    role TEXT,
    created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

    CREATE TABLE IF NOT EXISTS chats (
        id TEXT PRIMARY KEY,
        participant_id TEXT NOT NULL,
       title TEXT,
       created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
       updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
       ended_at TEXT,

        FOREIGN KEY (participant_id)
            REFERENCES participants(id)
    );

    CREATE TABLE IF NOT EXISTS messages (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        chat_id TEXT NOT NULL,
        role TEXT NOT NULL,
        content TEXT NOT NULL,
        interaction_mode TEXT,
        interaction_style TEXT,
        communication_mode TEXT,
        created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,

        FOREIGN KEY (chat_id)
            REFERENCES chats(id)
            ON DELETE CASCADE
    );
`);
// Migration: add participant profile fields to older databases
const participantColumns = db
    .prepare("PRAGMA table_info(participants)")
    .all()
    .map(column => column.name);

if (!participantColumns.includes("name")) {
    db.exec("ALTER TABLE participants ADD COLUMN name TEXT");
}

if (!participantColumns.includes("role")) {
    db.exec("ALTER TABLE participants ADD COLUMN role TEXT");
}
// Migration: add session end time to older chat tables
const chatColumns = db
    .prepare("PRAGMA table_info(chats)")
    .all()
    .map(column => column.name);

if (!chatColumns.includes("ended_at")) {
    db.exec("ALTER TABLE chats ADD COLUMN ended_at TEXT");
}
// Migration: add interaction mode to older message tables
const messageColumns = db
    .prepare("PRAGMA table_info(messages)")
    .all()
    .map(column => column.name);

if (!messageColumns.includes("interaction_mode")) {
    db.exec("ALTER TABLE messages ADD COLUMN interaction_mode TEXT");
}
if (!messageColumns.includes("communication_mode")) {
    db.exec("ALTER TABLE messages ADD COLUMN communication_mode TEXT");
}
// Research view: combine participant, session, and message data
db.exec(`
    DROP VIEW IF EXISTS conversation_research_view;

    CREATE VIEW conversation_research_view AS
    SELECT
        p.id AS participant_id,
        p.name AS participant_name,
        p.role AS participant_role,

        c.id AS chat_id,
        c.created_at AS session_started_at,
        c.ended_at AS session_ended_at,

        m.id AS message_id,
        m.role AS message_role,
        m.content AS content,
        m.interaction_mode AS interaction_mode,
        m.interaction_style AS interaction_style,
        m.communication_mode AS communication_mode,
        m.created_at AS message_created_at
        

    FROM messages m
    JOIN chats c
        ON m.chat_id = c.id
    JOIN participants p
        ON c.participant_id = p.id;
`);

console.log(
    "Conversation database initialized:",
    databasePath
);

module.exports = db;
