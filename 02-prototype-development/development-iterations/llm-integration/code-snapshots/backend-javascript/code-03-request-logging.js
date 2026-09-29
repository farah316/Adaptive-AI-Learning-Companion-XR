const express = require("express");
const OpenAI = require("openai");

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
        const question = req.body.question;

        if (!question || question.trim() === "") {
            return res.status(400).json({
                error: "Question is required."
            });
        }

        const response = await client.responses.create({
            model: "gpt-5.6-luna",
            input: question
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
    console.log(`XR Learning Companion backend running on port ${PORT}`);
});
