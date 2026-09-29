const express = require("express");
const OpenAI = require("openai");
const basePrompt = require("./prompts/basePrompt");

const app = express();
const PORT = 3000;

app.use(express.json());

const client = new OpenAI();

app.get("/", (req, res) => {
    res.json({
        status: "ok",
        message: "XR Learning Companion backend is running."
    });
});

app.post("/ask", async (req, res) => {
    console.log("POST /ask received:", req.body);

    try {
        const messages = req.body.messages;

        if (!messages || !Array.isArray(messages) || messages.length === 0) {
            return res.status(400).json({
                error: "Conversation messages are required."
            });
        }

        const response = await client.responses.create({
            model: "gpt-5.6-luna",
            instructions: basePrompt,
            input: messages
        });

        res.json({
            answer: response.output_text
        });

    } catch (error) {
        console.error("OpenAI request failed:", error);

        res.status(500).json({
            error: "Failed to get a response from OpenAI."
        });
    }
});

app.listen(PORT, () => {
    console.log(
        `XR Learning Companion backend running on port ${PORT}`
    );
});
