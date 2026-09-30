# LLM Integration Development Iterations

This folder preserves the main implementation iterations created during the
integration of the Large Language Model (LLM) with the Unity XR Learning
Companion.

Each iteration records an important development stage, including initial
implementations, identified problems, modifications, testing, and successful
solutions.

These files are preserved as historical development versions and are not
necessarily the latest production version of the system.

## Iteration History

### Iteration 01 - Initial API Key Detection

File: `iteration-01-initial-api-key-detection.cs`

The first implementation attempted to detect the OpenAI API key from a Windows environment variable.

The API key was not successfully detected by Unity using the initial approach.

This iteration is preserved to document the original implementation and the problem encountered.

---

### Iteration 02 - User-Scope API Key Detection

File: `iteration-02-user-scope-api-key-detection.cs`

The environment-variable lookup was modified to explicitly use the Windows User scope.

This change allowed Unity to successfully detect the API key during development.

This iteration documents the solution to the API-key detection problem identified in Iteration 01.

---

### Iteration 03 - Dynamic LLM Backend Integration

File: `iteration-03-dynamic-llm-backend-integration.md`

A Node.js backend was introduced and connected to the Unity XR prototype.

This iteration established the first working dynamic end-to-end interaction:

`Learner Input -> Unity -> Backend -> LLM -> Backend -> Unity`

Learner questions were entered dynamically through the interface rather than being hard-coded.

The iteration also documents the backend architecture, relevant Unity and backend code snapshots, security rationale, successful tests, and the current localhost limitation for direct Quest communication.

---

### Iteration 04 - Conversation Accumulation and Scrolling

File: `iteration-04-conversation-accumulation-and-scrolling.md`

The conversation interface was extended so that multiple learner-companion turns remain visible during the current session.

A Scroll View was introduced to keep accumulated conversation inside the available XR panel area while keeping the Question Input and Send button accessible.

This iteration also documents the important distinction between visible conversation history and actual conversational context available to the LLM.

---

### Iteration 05 - Base Prompt Engineering Version 1

File: `iteration-05-base-prompt-engineering-v1.md`

A separate prompt configuration was introduced through `prompts/basePrompt.js`.

Base Prompt Version 1 established common behaviour for the AI Learning Companion, including clear, learner-friendly, learning-focused, and concise responses.

The prompt was connected to the Node.js backend and tested with questions about machine learning, photosynthesis, and climate change.

The initial 2-to-4-sentence response guideline is documented as a researcher/UX design choice rather than a literature-derived pedagogical requirement.

The Supportive, Directive, and Socratic interaction styles remain separate future development stages.

---

## Current Iteration Status

| Iteration | Main Focus | Status |
|---|---|---|
| 01 | Initial API key detection | Completed - issue identified |
| 02 | User-scope API key detection | Completed - working |
| 03 | Dynamic LLM backend integration | Completed - working in Unity Editor |
| 04 | Conversation accumulation and scrolling | Completed - working |
| 05 | Base Prompt Engineering Version 1 | Completed - initial validation successful |
| 06 | Conversational Context V1 | Completed - context-dependent follow-up validated |
| 07 | Supportive Interaction Style V1 | Completed - behaviourally validated across five learner situations |

## Next Planned Development

Conversational Context V1 is now complete.

The next development priority is to implement and test the three educational interaction styles:

1. Supportive
2. Directive
3. Socratic

After the interaction styles, the planned development will continue with:

4. off-topic and non-learning question handling,
5. voice / text-to-speech interaction,
6. basic learner guidance for user testing,
7. persistent conversation storage and chat-history features, and
8. further avatar-response integration.

The next major prototype milestone is to prepare a sufficiently stable version for an initial formative test with students.

### Iteration 06 - Conversational Context V1

File: `iteration-06-conversational-context-v1.md`

Same-session conversational context was added so that the AI Learning Companion can use previous learner-companion turns when responding to follow-up questions.

Unity now maintains structured `user` and `assistant` messages separately from the visible conversation history and sends these messages to the backend as conversational context.

The implementation was successfully validated using a context-dependent follow-up question in which the companion correctly interpreted a reference to the previous discussion.

This iteration supports basic multi-turn dialogue within the active session. Persistent chat history and cross-session memory are not yet implemented.

---
