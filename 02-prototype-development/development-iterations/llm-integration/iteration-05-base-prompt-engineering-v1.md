# Iteration 05 - Base Prompt Engineering Version 1

## Development Period

19-22 September 2026

## Objective

After dynamic LLM communication, visible conversation accumulation, and scrolling were working, the next objective was to control the general behaviour of the AI Learning Companion.

During testing, unrestricted LLM responses could become longer than desirable for the XR Conversation Panel.

Therefore, Base Prompt Version 1 was introduced to provide a common learning-focused behaviour before implementing the separate Supportive, Directive, and Socratic interaction styles.

---

## Starting Point

Before this iteration, the backend sent the learner's dynamically entered question directly to the LLM.

Conceptually:

```text
Learner Question
      ↓
OpenAI LLM
      ↓
Generated Response
```

This successfully generated dynamic answers, but there was no dedicated system-level prompt defining how the AI Learning Companion should generally behave.

The generated responses could therefore vary in length and style.

---

## Why Prompt Engineering Was Introduced

The XR Conversation Panel has limited visible space compared with a conventional desktop chat interface.

Although scrolling had already been implemented, the goal was not simply to allow unlimited text.

The companion should normally provide responses that are:

- clear,
- educational,
- learner-friendly,
- concise by default, and
- suitable for reading inside the XR interface.

Prompt engineering was therefore introduced as a mechanism for controlling the general behaviour of the companion.

---

## Separation of Prompt Configuration

A dedicated `prompts` folder was created inside the Node.js backend.

The structure became:

```text
XR-LLM-Backend
├── server.js
└── prompts
    └── basePrompt.js
```

The base prompt was intentionally separated from:

- the Unity C# interaction code, and
- the main backend request logic.

The responsibilities are therefore separated as follows:

```text
Unity / C#
    ↓
XR interaction and user interface

Node.js Backend
    ↓
LLM communication

Prompt Files
    ↓
AI companion behaviour
```

---

## Rationale for Separate Prompt Files

Prompt design is an important part of the prototype because later development will introduce different educational interaction styles.

Keeping prompt configurations separate makes them easier to:

- modify,
- test,
- compare,
- document,
- version, and
- extend without repeatedly changing the main Unity implementation.

This structure also prepares the system for later prompt configurations representing:

- Supportive interaction,
- Directive interaction, and
- Socratic interaction.

The separation of prompt files is a **technical implementation decision**.

It is not being presented as a literature-derived requirement.

---

## Base Prompt Version 1 Code Snapshot

The following is the Base Prompt Version 1 implemented in:

`prompts/basePrompt.js`

```javascript
const basePrompt = `
You are an AI Learning Companion in an XR learning environment.

Your purpose is to help learners understand topics clearly through educational conversation.

Guidelines:
- Answer the learner's question directly.
- Use simple, clear, and learner-friendly language.
- Keep responses concise by default.
- Normally respond in 2 to 4 short sentences.
- Give longer explanations only when the learner asks for more detail or when the topic requires it.
- Use bullet points or steps only when they make the explanation easier to understand.
- Do not restrict the learner to a specific subject. You may help with questions from different learning domains.
- Focus on helping the learner understand rather than giving unnecessarily long responses.
- If the learner's message is clearly unrelated to learning, gently guide the conversation back toward a learning-focused interaction.
`;

module.exports = basePrompt;
```

This snapshot preserves the initial implemented version of the common prompt.

---

## Behaviour Defined by Base Prompt Version 1

The base prompt defines several common behaviours.

### Direct Responses

The companion should answer the learner's question directly rather than adding unnecessary introductory material.

### Learner-Friendly Language

The companion should use simple and clear language appropriate for an educational conversation.

### Concise Responses

Responses should normally remain short enough to be manageable in the XR Conversation Panel.

### Flexible Detail

The prompt does not impose an absolute maximum response length.

Longer explanations are allowed when:

- the learner asks for more detail, or
- the topic requires additional explanation.

### Broad Learning Domains

The AI Learning Companion is not restricted to one subject.

This is important because the prototype is intended to allow learners to ask questions across different learning domains.

### Learning-Focused Interaction

Clearly unrelated conversation should be gently redirected toward a learning-focused interaction.

---

## Response-Length Design Decision

Base Prompt Version 1 includes the instruction:

`Normally respond in 2 to 4 short sentences.`

This should be classified as a **researcher/UX design choice** at this stage.

It is not being claimed as a literature-derived pedagogical requirement.

The decision was introduced because unrestricted responses could become unnecessarily long for the current XR text interface.

The purpose was to create an initial balance between:

- sufficient educational explanation, and
- manageable text presentation inside the XR interface.

The instruction remains flexible because longer responses are allowed when required.

The 2-to-4-sentence guideline may later be refined based on:

- further development testing,
- pilot testing,
- learner feedback, and
- the requirements of the different interaction styles.

---

## Difference Between Base Prompt and Interaction-Style Prompts

Base Prompt Version 1 provides behaviour intended to be common across the AI Learning Companion.

It does **not** currently implement the thesis interaction styles.

The planned styles remain:

### Supportive

The companion will emphasize encouragement, reassurance, and positive learning support.

### Directive

The companion will provide more explicit structure, explanations, and step-by-step guidance where appropriate.

### Socratic

The companion will guide reflection through questions rather than immediately providing complete answers where appropriate.

These interaction styles will be developed separately.

Therefore, the current Base Prompt should not be described as the implementation of any one of these three styles.

---

## Connecting the Base Prompt to the Backend

The base prompt was imported into `server.js`.

The following line was added near the backend imports:

```javascript
const basePrompt = require("./prompts/basePrompt");
```

The LLM request was then updated so that the base prompt was passed separately from the learner's question.

The relevant request became:

```javascript
const response = await client.responses.create({
    model: "gpt-5.6-luna",
    instructions: basePrompt,
    input: question
});
```

This separates:

```text
instructions
    ↓
How the AI Learning Companion should behave

input
    ↓
What the learner is currently asking
```

---

## Backend Request Flow After Prompt Integration

After this change, the interaction conceptually became:

```text
Learner Question
      ↓
Unity
      ↓
Node.js Backend
      ↓
Base Prompt + Learner Question
      ↓
LLM
      ↓
Generated Educational Response
      ↓
Backend
      ↓
Unity Conversation Panel
```

The learner's question remains dynamic.

The base prompt provides the common behavioural guidance for the generated response.

---

## Backend Restart

After connecting the prompt file to `server.js`, the backend was restarted so that the updated configuration would be loaded.

The backend was started using:

```cmd
cd C:\Users\atqui\XR-LLM-Backend
node server.js
```

The server reported:

```text
XR Learning Companion backend running on port 3000
```

The Unity prototype was then used to validate the new prompt behaviour.

---

## Validation Strategy

Base Prompt Version 1 was tested using questions from different learning topics.

The purpose was not to conduct a formal learner evaluation at this stage.

The purpose was to perform development testing and determine whether the prompt produced the intended initial behaviour.

Three questions were used during this validation stage.

---

## Test 1 - Machine Learning

Learner question:

```text
What is machine learning?
```

### Observed Result

The companion provided a concise explanation of machine learning and included a simple example involving classification.

The response remained focused on the learner's question and was noticeably more concise than the earlier unrestricted response behaviour.

### Interpretation

This test indicated that the base prompt could produce a short educational explanation without restricting the response to an unhelpful one-line definition.

### Status

**Successful**

---

## Test 2 - Photosynthesis

Learner question:

```text
Explain photosynthesis.
```

### Observed Result

The companion provided a concise educational explanation while still including useful supporting information.

The response remained manageable inside the conversation interface.

The earlier conversation also remained available through the Scroll View.

### Interpretation

This test provided another example of the base prompt producing concise educational content for a different learning topic.

### Status

**Successful**

---

## Test 3 - Climate Change

Learner question:

```text
Why does climate change happen, and how does it affect people?
```

### Purpose of This Test

This question was intentionally more complex because it contains two related requirements:

1. explain why climate change happens, and
2. explain how it affects people.

This provided a useful test of whether the response-length guidance would prevent the companion from adequately addressing a multi-part question.

### Observed Result

The generated response addressed both parts of the question.

It explained causes involving human activities, fossil fuels, greenhouse gases, and heat trapping.

It also described impacts involving areas such as:

- increasing temperatures,
- melting ice,
- sea-level rise,
- extreme weather,
- health,
- food,
- homes, and
- displacement.

Despite addressing multiple aspects, the response remained relatively concise.

### Interpretation

This test suggested that the initial prompt could encourage shorter responses without forcing every answer into an overly rigid length.

### Status

**Successful**

---

## Initial Evaluation

The three development tests represented different question types:

```text
Machine Learning
→ General conceptual explanation

Photosynthesis
→ Science explanation

Climate Change
→ Multi-part explanatory question
```

Across these tests, the observed behaviour included:

- concise responses,
- clear educational explanations,
- learner-friendly language,
- responses across different learning topics, and
- sufficient information for a more complex question.

Based on these initial development tests, Base Prompt Version 1 was considered functional for the current prototype stage.

---

## Important Evaluation Limitation

These tests are development tests.

They are **not a formal evaluation of learning effectiveness**.

The tests do not demonstrate that:

- learners learn more,
- the prompt improves learning outcomes,
- the response length is optimal, or
- the prompt is preferred by learners.

Such conclusions would require appropriate learner evaluation and evidence.

At this stage, the tests only show that the implemented prompt produced the intended initial response behaviour during prototype development.

---

## Design Classification

The decisions in this iteration should be classified carefully.

### Technical Implementation Decisions

- storing prompts in separate JavaScript files,
- importing the prompt into `server.js`,
- passing the base prompt separately from learner input.

### Researcher / UX Design Choices

- concise responses by default,
- the initial 2-to-4-sentence guideline,
- broad-domain question support,
- gently redirecting clearly unrelated conversation toward learning.

### Future Literature-Informed Interaction Design

The later Supportive, Directive, and Socratic prompt configurations will be developed with reference to the relevant literature and thesis research design.

This distinction prevents implementation choices from being incorrectly presented as findings from previous research.

---

## Current Limitations

Base Prompt Version 1 is an initial prompt configuration.

It has not yet been:

- formally evaluated with learners,
- compared against alternative base prompts,
- tested as part of the three interaction styles,
- refined through pilot-study feedback, or
- evaluated for learning outcomes.

Additionally, previous conversation turns are still not yet being supplied to the LLM as complete conversational context.

Therefore, prompt behaviour currently operates on the learner input available to the request rather than a fully implemented persistent multi-turn conversation architecture.

---

## Status

**Separate prompt configuration:** Working

**Base Prompt Version 1:** Implemented

**Base prompt connected to backend:** Working

**Dynamic learner input preserved:** Working

**Concise-response behaviour:** Observed during initial tests

**Broad-domain questions:** Tested across multiple topics

**Supportive mode:** Not yet implemented

**Directive mode:** Not yet implemented

**Socratic mode:** Not yet implemented

**Full conversational context:** Not yet implemented

**Formal learner evaluation:** Not yet conducted

---

## Result

Base Prompt Version 1 established the first explicit behavioural configuration for the AI Learning Companion.

The prototype now combines:

```text
Dynamic Learner Input
        +
Backend LLM Communication
        +
Visible Conversation Accumulation
        +
Scrollable Conversation Interface
        +
Base Prompt Behaviour
```

This provides a stronger foundation for developing the three educational interaction styles later in the project.

---

## Next Development Step

The immediate next technical priority is to implement actual conversational context.

The goal is to move from:

```text
Previous messages are visible to the learner
```

toward:

```text
Previous messages are available to the LLM
        ↓
The LLM can respond using the earlier dialogue
```

After conversational context is established, the planned development sequence includes:

1. New Chat functionality,
2. persistent chat/session storage,
3. multiple chats per user,
4. pseudonymous user or participant separation,
5. visible chat-history interface, and
6. Supportive, Directive, and Socratic interaction-style prompts.
