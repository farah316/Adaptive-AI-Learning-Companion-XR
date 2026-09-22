# Iteration 03 - Dynamic LLM Backend Integration

## Development Period

19-22 September 2026

## Objective

The objective of this iteration was to move beyond API-key detection and establish a working end-to-end communication pipeline between the Unity XR prototype and an LLM.

The required interaction was:

Learner Question  
→ Unity  
→ Backend  
→ OpenAI LLM  
→ Backend  
→ Unity  
→ Conversation Panel

A key requirement was that the learner's question must be entered dynamically through the XR interface rather than being hard-coded in the application.

---

## Starting Point

The previous LLM integration iterations focused on detecting the OpenAI API key during development.

Iteration 01 tested the initial environment-variable approach.

Iteration 02 successfully detected the API key using the Windows User environment-variable scope.

However, detecting an API key did not yet provide a complete learner-to-LLM interaction.

The prototype still needed a mechanism to:

- receive the learner's actual question,
- send it to an LLM,
- receive the generated response, and
- display the response inside the XR Conversation Panel.

---

## Architecture Decision

A separate Node.js backend was introduced between Unity and the OpenAI API.

The architecture became:

Unity / C#  
→ HTTP Request  
→ Node.js Backend / JavaScript  
→ OpenAI API  
→ Node.js Backend  
→ Unity

The local backend project is stored at:

`C:\Users\atqui\XR-LLM-Backend`

The backend runs on port:

`3000`

During Unity Editor development, the endpoint is:

`http://localhost:3000/ask`

---

## Why a Backend Was Introduced

The backend was introduced primarily to separate the XR client from the permanent API credential and LLM-service logic.

Embedding a permanent API key directly inside the Unity application would be inappropriate for a distributable XR application because client-side application files can potentially expose embedded credentials.

The backend also creates a dedicated layer for later functionality such as:

- prompt management,
- conversation context,
- session management,
- chat history,
- interaction logging, and
- educational interaction modes.

This is a technical implementation and security decision.

---

## Backend Implementation

The backend was implemented using Node.js and JavaScript.

The server uses Express to receive HTTP requests from Unity.

A `/ask` endpoint receives the learner's question.

The endpoint first checks whether a valid question has been provided.

If the question is missing or empty, the backend returns an error rather than sending an unnecessary LLM request.

For a valid question, the backend sends the learner input to the OpenAI API and returns the generated response to Unity.

---

## Backend Code Snapshot

The following code represents the backend implementation used in this iteration to receive a dynamically entered learner question, send it to the LLM, and return the generated answer to Unity.

```javascript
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
```

This code snapshot represents the backend before Base Prompt Version 1 was introduced.

At this stage, the learner's question was sent directly as the LLM input. Prompt-management functionality was added in a later iteration.

---

## Unity Implementation

`LLMManager.cs` was extended to support dynamic learner input.

The Unity implementation reads the question from the TMP Input Field.

If the field is empty, the request is not sent.

For a valid question, Unity:

1. reads the learner's question,
2. converts the request data to JSON,
3. sends an HTTP POST request to the `/ask` endpoint,
4. waits for the backend response,
5. parses the returned answer,
6. displays the answer in `ConversationText`, and
7. clears the Question Input after a successful interaction.

Error handling was also included for failed backend requests.

---

## Unity Code Snapshot

The following `LLMManager.cs` version represents the dynamic Unity-to-backend communication implemented during this iteration.

```csharp
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class LLMManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField questionInput;
    public TMP_Text conversationText;

    [Header("Backend")]
    public string backendUrl = "http://localhost:3000/ask";

    [System.Serializable]
    private class QuestionRequest
    {
        public string question;
    }

    [System.Serializable]
    private class AnswerResponse
    {
        public string answer;
    }

    public void SendQuestion()
    {
        string question = questionInput.text.Trim();

        if (string.IsNullOrEmpty(question))
        {
            Debug.LogWarning("Question is empty.");
            return;
        }

        conversationText.text =
            "Learner: " + question +
            "\n\nCompanion: Thinking...";

        StartCoroutine(SendQuestionToBackend(question));
    }

    private IEnumerator SendQuestionToBackend(string question)
    {
        QuestionRequest requestData = new QuestionRequest
        {
            question = question
        };

        string json = JsonUtility.ToJson(requestData);

        using (UnityWebRequest request =
               new UnityWebRequest(backendUrl, "POST"))
        {
            byte[] bodyRaw =
                System.Text.Encoding.UTF8.GetBytes(json);

            request.uploadHandler =
                new UploadHandlerRaw(bodyRaw);

            request.downloadHandler =
                new DownloadHandlerBuffer();

            request.SetRequestHeader(
                "Content-Type",
                "application/json"
            );

            yield return request.SendWebRequest();

            if (request.result ==
                UnityWebRequest.Result.Success)
            {
                AnswerResponse response =
                    JsonUtility.FromJson<AnswerResponse>(
                        request.downloadHandler.text
                    );

                conversationText.text =
                    "Learner: " + question +
                    "\n\nCompanion: " + response.answer;

                questionInput.text = "";

                Debug.Log(
                    "LLM response received successfully."
                );
            }
            else
            {
                conversationText.text =
                    "Learner: " + question +
                    "\n\nCompanion: Sorry, I could not get a response.";

                Debug.LogError(
                    "Backend request failed: " +
                    request.error +
                    "\n" +
                    request.downloadHandler.text
                );
            }
        }
    }
}
```

This code represents the stage before in-session conversation accumulation was introduced.

At this point, each successful response replaced the previous text displayed in `ConversationText`.

Preserving multiple learner-companion turns was implemented in the next iteration.

---

## Dynamic Input Requirement

No learner question is hard-coded into the interaction pipeline.

The question is taken directly from the learner's current input.

This is important because the AI Learning Companion is intended to support open-ended learning interaction rather than a predefined set of questions.

The system is also not restricted to one learning subject at this stage.

---

## Backend Startup

During development, the backend is started using:

```cmd
cd C:\Users\atqui\XR-LLM-Backend
node server.js
```

A successful startup reports:

```text
XR Learning Companion backend running on port 3000
```

The backend must remain running while Unity communicates with the local endpoint.

---

## Successful End-to-End Test

The dynamic communication pipeline was tested in the Unity Editor.

Learner-entered questions included:

- `What is AI?`
- `Why is the sky blue?`
- `What is machine learning?`

The questions were entered through the prototype interface rather than being stored as fixed questions in the source code.

For each successful request:

1. Unity captured the learner input.
2. Unity sent the question to the local backend.
3. The backend sent the request to the LLM.
4. The backend received the generated answer.
5. Unity received the backend response.
6. The answer appeared inside the Conversation Panel.

---

## Result

The following pipeline was successfully established:

`QuestionInput -> Send -> Backend -> LLM -> Backend -> ConversationText`

This was the first working end-to-end dynamic LLM interaction in the prototype.

The iteration therefore moved the project from API configuration and testing into actual learner-to-AI communication.

---

## Security Consideration

The permanent API credential is not stored directly inside the Unity source code or intentionally committed to the GitHub repository.

The backend architecture separates the client application from the LLM credential.

This is particularly important for the later Quest application because a secret credential should not be packaged directly inside the client build.

No API key or secret credential is included in this development record.

---

## Current Limitation

The Unity Editor currently communicates with:

`http://localhost:3000/ask`

This works because Unity and the Node.js backend are running on the same development computer.

When the application runs directly on the Meta Quest headset, `localhost` refers to the headset itself rather than the development computer.

Therefore, this configuration is not yet sufficient for direct Quest-to-backend LLM communication.

A later iteration will need to make the backend reachable from the Quest device through an appropriate network configuration or hosted backend.

---

## Design Classification

This iteration mainly contains **technical implementation decisions**.

The use of:

- a Node.js backend,
- HTTP communication,
- a `/ask` endpoint, and
- separation of the API credential from Unity

should not be presented as literature-derived pedagogical decisions.

These choices provide the technical infrastructure required to investigate the learner's interaction with the AI companion, which is the main research focus.

---

## Status

**Dynamic learner input:** Working

**Unity-to-backend communication:** Working

**Backend-to-LLM communication:** Working

**LLM response returned to Unity:** Working

**Response displayed in Conversation Panel:** Working

**Hard-coded learner questions:** Not used

**Direct Quest-to-backend LLM communication:** Not yet implemented

---

## Next Iteration

After establishing dynamic LLM communication, the next problem was conversation continuity inside the interface.

Initially, each new interaction replaced the previous visible text.

The next iteration therefore focused on:

- preserving multiple learner-companion turns during the current session, and
- introducing scrolling so that accumulated conversation remains usable inside the XR Conversation Panel.
