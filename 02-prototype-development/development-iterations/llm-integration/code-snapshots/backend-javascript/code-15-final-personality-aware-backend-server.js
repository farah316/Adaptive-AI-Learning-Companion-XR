
const express = require("express");
const OpenAI = require("openai");
const db = require("./database");
const multer = require("multer");
const fs = require("fs");
const basePrompt = require("./prompts/basePrompt");
const supportivePrompt = require("./prompts/supportivePrompt");
// const validateSupportiveResponse = require("./supportiveResponseValidator");
const directivePrompt = require("./prompts/directivePrompt");
const socraticPrompt = require("./prompts/socraticPrompt");
const selectAdaptiveStyle = require("./adaptive/adaptiveStyleSelector");


const app = express();
const PORT = 3000;

app.use(express.json());

const client = new OpenAI();
const storage = multer.diskStorage({
    destination: function (req, file, cb) {
        cb(null, "uploads/");
    },

    filename: function (req, file, cb) {
        cb(null, Date.now() + ".wav");
    }
});

const upload = multer({ storage: storage });

app.get("/", (req, res) => {
    res.json({
        status: "ok",
        message: "XR Learning Companion backend is running."
    });
});
app.post("/transcribe", upload.single("audio"), async (req, res) => {
    try {
        if (!req.file) {
            return res.status(400).json({
                error: "No audio file received."
            });
        }

        console.log("Audio received for transcription:", req.file.path);

        const transcription = await client.audio.transcriptions.create({
            file: fs.createReadStream(req.file.path),
            model: "gpt-4o-mini-transcribe"
        });

        fs.unlinkSync(req.file.path);

        console.log("Transcription:", transcription.text);

        res.json({
            text: transcription.text
        });

    } catch (error) {
        console.error("Transcription failed:", error);

        if (req.file && fs.existsSync(req.file.path)) {
            fs.unlinkSync(req.file.path);
        }

        res.status(500).json({
            error: "Failed to transcribe audio."
        });
    }
});
app.post("/tts", async (req, res) => {
    try {
        const text = req.body.text;
        const interactionStyle = req.body.interactionStyle;

        if (!text || text.trim() === "") {
            return res.status(400).json({
                error: "Text is required for TTS."
            });
        }

        console.log("TTS request received:", text);
        let voiceInstructions;

if (interactionStyle === "supportive") {
    voiceInstructions =
        "Use one consistent natural female voice throughout the response. Speak like a warm, caring and supportive female university tutor. Sound gentle, patient, reassuring and encouraging. Explain things calmly and clearly, with a soft conversational tone and natural pauses. Use subtle warmth and empathy, especially when the learner may be confused. Do not sound dramatic, overly cheerful, patronizing, robotic, or like a narrator.";
}
else if (interactionStyle === "directive") {
    voiceInstructions =
        "Use one consistent natural female voice throughout the response. Speak like a confident and helpful female university tutor giving clear guidance. Sound focused, composed and assured. Use a normal conversational pace with clear emphasis on important instructions. Be direct without sounding harsh, commanding, dramatic, robotic, or like a narrator.";
}
else if (interactionStyle === "socratic") {
    voiceInstructions =
        "Use one consistent natural female voice throughout the response. Speak like a thoughtful and curious female university tutor guiding a student through questions. Sound calm, interested and reflective. Use natural questioning intonation and small thoughtful pauses. Encourage the learner to think without sounding theatrical, overly expressive, robotic, or like a narrator.";
}
else {
    voiceInstructions =
        "Use one consistent natural female voice throughout the response. Speak naturally like a friendly female university tutor in a normal one-to-one conversation. Keep the delivery calm, clear, relaxed and conversational.";
}
        const speech = await client.audio.speech.create({
    model: "gpt-4o-mini-tts",
    voice: "marin",
    input: text,
    instructions: voiceInstructions,
    response_format: "mp3"
});

        const audioBuffer = Buffer.from(
            await speech.arrayBuffer()
        );

        res.setHeader("Content-Type", "audio/mpeg");
        res.send(audioBuffer);

        console.log("TTS audio generated successfully.");

    } catch (error) {
        console.error("TTS failed:", error);

        res.status(500).json({
            error: "Failed to generate speech."
        });
    }
});

app.post("/ask", async (req, res) => {
    console.log("POST /ask received:", req.body);

    try {
        const participantId = req.body.participantId;
        const participantName = req.body.participantName;
        const participantRole = req.body.participantRole;
        const chatId = req.body.chatId;
        const interactionMode = req.body.interactionMode;
        const communicationMode = req.body.communicationMode;
        const selectedStyle = req.body.selectedStyle;
        const activeTaskContext = req.body.activeTaskContext || "";
        const messages = req.body.messages;

        console.log("Interaction mode:", interactionMode);
        console.log("Selected style:", selectedStyle);

        let activeStylePrompt;
let activeStyle;

if (interactionMode === "manual") {
    if (selectedStyle === "supportive") {
        activeStylePrompt = supportivePrompt;
        activeStyle = "supportive";
    }
    else if (selectedStyle === "directive") {
        activeStylePrompt = directivePrompt;
        activeStyle = "directive";
    }
    else if (selectedStyle === "socratic") {
        activeStylePrompt = socraticPrompt;
        activeStyle = "socratic";
    }
    else {
        return res.status(400).json({
            error: "Invalid manual interaction style."
        });
    }
}
if (interactionMode === "adaptive") {
    activeStyle = await selectAdaptiveStyle(client, messages);

    if (activeStyle === "supportive") {
        activeStylePrompt = supportivePrompt;
    }
    else if (activeStyle === "directive") {
        activeStylePrompt = directivePrompt;
    }
    else if (activeStyle === "socratic") {
        activeStylePrompt = socraticPrompt;
    }
    else {
        return res.status(500).json({
            error: "Adaptive selector returned an invalid interaction style."
        });
    }
}

console.log("Active style:", activeStyle);

console.log(
    "Active prompt preview:",
    activeStylePrompt?.slice(0, 250)
);

console.log(
    "Active prompt length:",
    activeStylePrompt?.length
);
        if (!messages || !Array.isArray(messages) || messages.length === 0) {
            return res.status(400).json({
                error: "Conversation messages are required."
            });
        }
// Ensure participant exists and store participant profile information
db.prepare(`
    INSERT INTO participants (id, name, role)
    VALUES (?, ?, ?)
    ON CONFLICT(id) DO UPDATE SET
        name = excluded.name,
        role = excluded.role
`).run(
    participantId,
    participantName,
    participantRole
);

// Ensure chat exists for the current participant
db.prepare(`
    INSERT OR IGNORE INTO chats (id, participant_id)
    VALUES (?, ?)
`).run(
    chatId,
    participantId
);

// Get the latest learner message
const latestUserMessage = messages[messages.length - 1];

// Save the latest learner message
db.prepare(`
    INSERT INTO messages (
        chat_id,
        role,
        content,
        interaction_mode,
        interaction_style,
        communication_mode
    )
    VALUES (?, ?, ?, ?, ?, ?)
`).run(
    chatId,
    "user",
    latestUserMessage.content,
    interactionMode,
    null,
    communicationMode
);

        const taskInstructions = activeTaskContext.trim()
    ? `
ACTIVE LEARNING TASK CONTEXT:
${activeTaskContext}

The learner has voluntarily activated this task.

Use this scenario as background context when answering
questions related to the task.

The learner may ask short or follow-up questions.
Interpret these questions using the active scenario
and the conversation history when relevant.

Do not require the learner to repeat the scenario.

If the learner asks about an unrelated topic,
answer normally without forcing the task context.

Do not automatically start discussing the task.
Wait for the learner's question.

Continue following the selected tutoring style.
`
    : "";

const communicationInstructions =
    communicationMode === "voice"
        ? `
COMMUNICATION MODE: VOICE

Use natural spoken language.
Keep explanations comfortable to listen to.
Avoid Markdown formatting and unnecessary code blocks.
`
        : `
COMMUNICATION MODE: TEXT

Use concise, readable explanations suitable for the XR conversation panel.
`;

const personalityInstructions = `
CURRENT TUTORING PERSONALITY: ${activeStyle}

The current tutoring personality governs the teaching behavior of this response.

Previous assistant messages may have been generated using different tutoring personalities.

Use conversation history to maintain factual continuity and understand the learner's progress.

Do not imitate the teaching behavior of earlier assistant messages when it conflicts with the current personality.

Follow the current personality's teaching approach throughout the response.
`;

const response = await client.responses.create({
    model: "gpt-5.6-luna",
    instructions: [
        basePrompt,
        activeStylePrompt,
        taskInstructions,
        communicationInstructions,
        personalityInstructions
    ].filter(Boolean).join("\n\n"),
    input: messages
});

let finalAnswer = response.output_text;

 // Save the AI response
db.prepare(`
    INSERT INTO messages (
        chat_id,
        role,
        content,
        interaction_mode,
        interaction_style,
        communication_mode
    )
    VALUES (?, ?, ?, ?, ?, ?)
`).run(
    chatId,
    "assistant",
    finalAnswer,
    interactionMode,
    activeStyle,
    communicationMode
);

res.json({
    answer: finalAnswer,
    interactionStyle: activeStyle
});
    } catch (error) {
        console.error("OpenAI request failed:", error);

        res.status(500).json({
            error: "Failed to get a response from OpenAI."
        });
    }
});

// End the current chat session and store its end time
app.post("/end-session", (req, res) => {
    try {
        const chatId = req.body.chatId;

        if (!chatId) {
            return res.status(400).json({
                error: "Chat ID is required."
            });
        }

        const result = db.prepare(`
            UPDATE chats
            SET ended_at = CURRENT_TIMESTAMP,
                updated_at = CURRENT_TIMESTAMP
            WHERE id = ?
        `).run(chatId);

        if (result.changes === 0) {
            return res.status(404).json({
                error: "Chat session not found."
            });
        }

        console.log("Session ended:", chatId);

        res.json({
            status: "ok",
            message: "Session ended successfully."
        });

    } catch (error) {
        console.error("Failed to end session:", error);

        res.status(500).json({
            error: "Failed to end session."
        });
    }
});

app.listen(PORT, () => {
    console.log(
        `XR Learning Companion backend running on port ${PORT}`
    );
});
