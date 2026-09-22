# Dynamic LLM Interaction, Conversation Display, Scrolling, and Base Prompt Engineering

## Development Date

19 September 2026 to 22 September 2026

## Development Objective

The objective of this development stage was to move the XR Learning Companion
from the initial LLM setup toward a usable conversational prototype.

The main goals were to:

1. establish dynamic communication between the learner, Unity, a backend
   service, and the OpenAI API,
2. display real LLM-generated responses inside the existing XR Conversation
   Panel,
3. preserve multiple learner-companion turns during the current session,
4. make longer conversations readable through a scrollable conversation area,
5. verify text interaction in the Meta Quest headset using the system keyboard,
   and
6. introduce an initial base prompt that keeps the AI Learning Companion's
   responses concise, clear, and learning-focused.

This stage builds on the earlier Conversation Panel and API configuration work.

---

# 1. Existing Conversation Panel as the Interaction Interface

The existing `ConversationPanel` was retained as the main text-based interface
between the learner and the AI Learning Companion.

A separate replacement interface was not created. Instead, the existing panel
was extended so that the interaction could gradually become functional.

The relevant interface components include:

- `ConversationCanvas`
- `ConversationText`
- `QuestionInput`
- `SendButton`
- a movable/grabbable `ConversationPanel`

The panel remains positioned inside the XR learning environment near the AI
companion.

## Rationale

Reusing the existing panel maintains continuity with the previous prototype
design and avoids introducing a second conversational interface.

The panel also provides a visible transcript of the learner-companion
interaction. This is useful during development because both the learner's
question and the companion's response can be inspected directly inside the XR
interface.

This is currently a researcher design and implementation decision rather than a
claim that this interface design is pedagogically superior to other possible
interfaces.

---

# 2. Learner Text Input Interface

A TMP Input Field is used as the learner's text-entry component.

The input field contains the placeholder:

`Type your question here...`

A `SendButton` is positioned beside the input field.

The intended interaction flow is:

`Learner types question -> Send -> LLM request -> AI response -> Conversation Panel`

The system does not rely on a hard-coded learner question. The text entered by
the learner is read dynamically and passed into the LLM communication
pipeline.

## Rationale

Dynamic input is necessary because the intended AI Learning Companion should
support open-ended learner questions rather than a predefined list of
questions.

The system is not currently restricted to a single academic subject. The
evaluation population may later include first-year software students, but this
does not define a software-only subject boundary for the conversational system.

---

# 3. XR UI and Meta Quest Text Interaction

The text interface was also tested as an XR interaction rather than only as a
desktop Unity interface.

The existing Unity XR Interaction Toolkit rig was retained.

The active setup includes:

- XR Origin (XR Rig)
- Main Camera
- left and right XR controllers
- Near-Far Interactors
- EventSystem
- Input System UI Input Module
- Tracked Device Graphic Raycaster on the World Space Canvas

The Main Camera was assigned as the Event Camera for the Conversation Canvas.

The existing XR rig was not replaced with a separate Meta camera rig.

---

# 4. Meta XR System Keyboard Configuration

Meta XR Core SDK was added to support the required Quest functionality while
retaining the existing Unity XR Interaction Toolkit and OpenXR-based setup.

An empty GameObject named:

`MetaXRManager`

was created.

An `OVR Manager` component was added to this GameObject.

The relevant Quest configuration included:

- Focus Aware enabled
- Requires System Keyboard enabled
- Tracked Keyboard Support left unchanged

The project setup also required the Android application entry to use
GameActivity.

The Meta XR onboarding process was not used to replace the existing XR rig.

## Test Result

The Meta Quest system keyboard was successfully opened when the learner
selected the TMP Question Input field.

Text entered through the Quest system keyboard appeared correctly in the input
field.

This verified that the learner can provide text questions from inside the
headset.

## Rationale

Only the Meta XR functionality required for the current prototype was added.
The existing XR rig was preserved to reduce unnecessary architectural changes
to a setup that was already functioning.

---

# 5. Conversation Panel Grab Interaction

The Conversation Panel continued to use:

- Box Collider
- Rigidbody
- XR Grab Interactable

The panel was tested in the Quest headset.

The controller Grip interaction successfully allowed the learner to grab and
move the panel.

The panel's Box Collider was also explicitly assigned in the XR Grab
Interactable collider configuration during troubleshooting.

## Troubleshooting Note

The panel interaction was verified after explicitly assigning the collider.

However, Unity XR Interaction Toolkit can also automatically identify suitable
colliders in some configurations. Therefore, the explicit collider assignment
is documented as part of the troubleshooting and verification process rather
than being claimed as the definitive single cause of the earlier interaction
problem.

---

# 6. Backend Architecture for LLM Communication

The LLM integration was moved toward a client-backend architecture.

The development backend is stored locally at:

`C:\Users\atqui\XR-LLM-Backend`

The backend is implemented using Node.js and JavaScript.

The backend currently includes a `/ask` endpoint that receives a learner
question from Unity, sends the request to the OpenAI API, and returns the
generated answer.

The development flow is:

`Learner -> Unity -> Node.js backend -> OpenAI API -> backend -> Unity -> Conversation Panel`

The backend can currently be started using:

```cmd
cd C:\Users\atqui\XR-LLM-Backend
node server.js
```
During testing, the server confirmed:

```cmd
XR Learning Companion backend running on port 3000
```

---

# 7. API Key Security and Backend Rationale

The permanent OpenAI API key is not embedded directly inside the Unity application or committed to the GitHub repository.

The backend approach provides a separation between the XR client and the secret API credential.

During local development, the API credential is stored outside the Unity source code.

## Rationale

A secret API credential should not be packaged inside a distributable XR application because client-side application files can potentially expose the credential.

Using a backend also provides a suitable location for later functionality such as:

- prompt management,
- conversation context,
- session management,
- chat history,
- interaction logging, and
- different educational interaction modes.

This is a technical implementation and security decision.

---

# 8. Current Editor Backend Address

During Unity Editor testing, the backend address is currently configured as:

`http://localhost:3000/ask`

This configuration works because both the Unity Editor and the Node.js backend are running on the same development computer.

## Important Limitation for Quest

`localhost` cannot be used in the same way when the application runs directly on the Meta Quest headset.

From the Quest device, `localhost` refers to the Quest itself rather than the development computer.

Therefore, a later Quest LLM test will require the backend to be reachable from the headset, for example through the development computer's local network address or through a securely hosted backend.

This remains a future implementation step.

---

# 9. Dynamic Unity-to-LLM Communication

`LLMManager.cs` was extended from the earlier API-configuration stage into a dynamic communication component.

The current interaction retrieves the learner's text from the TMP Input Field.

If the question is empty, the request is not sent.

For a valid question, Unity sends a JSON request to the backend `/ask` endpoint.

The backend sends the request to the LLM and returns the generated answer.

Unity then displays the returned answer in `ConversationText`.

The learner input field is cleared after a successful interaction.

Error handling is also included so that the interface can provide a fallback message when a backend request fails.

## Successful Dynamic Tests

The system successfully generated responses to real learner-entered questions, including examples such as:

- `What is AI?`
- `Why is the sky blue?`
- `What is machine learning?`

These questions were entered dynamically rather than being hard-coded in the Unity script.

## Milestone

The following basic pipeline was therefore verified in the Unity Editor:

`QuestionInput -> Send -> Backend -> LLM -> Response -> ConversationText`

This represents the first working end-to-end dynamic LLM interaction in the prototype.

---

# 10. In-Session Conversation Accumulation

The initial implementation replaced the previous conversation text whenever a new question was submitted.

This behaviour was modified so that learner and companion messages accumulate during the current session.

The visible conversation now follows this structure:

Learner: Question 1

Companion: Answer 1

Learner: Question 2

Companion: Answer 2

This allows the learner to review earlier exchanges instead of seeing only the most recent response.

## Important Distinction

The current implementation provides **visible in-session conversation history**.

It does **not yet provide full conversational context to the LLM**.

At this stage, displaying previous messages in Unity does not automatically mean that the LLM receives or remembers those earlier turns.

Actual conversational context will require previous messages or session state to be included in later requests or maintained through an appropriate backend conversation mechanism.

This distinction is important for the next development stage.

---

# 11. Problem: Conversation Text Became Too Large

Once multiple conversation turns were preserved, the amount of visible text increased.

Longer responses and multiple learner-companion turns could extend beyond the usable area of the Conversation Panel.

This created a usability problem because the conversation needed to remain inside the panel while the Question Input and Send button remained accessible.

A scrollable conversation area was therefore introduced.

---

# 12. Scroll View Implementation

A Unity Scroll View was added to the existing Conversation Canvas.

The existing `ConversationText` was moved inside the Scroll View rather than creating a duplicate conversation text component.

The resulting hierarchy is:

ConversationPanel  
└── ConversationCanvas  
    ├── PanelBackground  
    ├── GrabHeader  
    │   └── HeaderTitle  
    ├── QuestionInput  
    │   └── Text Area  
    ├── SendButton  
    │   └── Text (TMP)  
    └── Scroll View  
        ├── Viewport  
        │   └── Content  
        │       └── ConversationText  
        ├── Scrollbar Horizontal  
        └── Scrollbar Vertical

The important structural change was moving `ConversationText` under:

`Scroll View -> Viewport -> Content`

This allows the conversation content to grow while the visible conversation area remains constrained by the Scroll View.

---

# 13. Scroll Content Configuration

The `Content` object was configured to expand vertically according to the amount of conversation text.

The Content RectTransform was configured with a top-aligned horizontal stretch.

A `Content Size Fitter` was configured with:

- Horizontal Fit: Unconstrained
- Vertical Fit: Preferred Size

A `Vertical Layout Group` was configured with:

- Padding: 0
- Spacing: 0
- Child Alignment: Upper Left
- Control Child Size Width: enabled
- Control Child Size Height: enabled
- Use Child Scale: disabled
- Child Force Expand Width: disabled
- Child Force Expand Height: disabled

The `ConversationText` RectTransform was also configured with a top-aligned horizontal stretch.

For `ConversationText`, the `Content Size Fitter` was configured with:

- Horizontal Fit: Unconstrained
- Vertical Fit: Preferred Size

Text wrapping remained enabled and the text overflow setting remained available for the dynamically growing content.

## Rationale

The conversation content needs to grow vertically as additional learner and companion messages are added.

The Scroll View provides a fixed visible window while the underlying content can become taller than that window.

This allows the learner to review earlier conversation without allowing the conversation text to extend outside the intended interface.

---

# 14. Scroll View Test Result

The scrolling behaviour was tested using an accumulated conversation containing multiple learner-companion turns.

The test verified that:

- multiple conversation turns remained available,
- the conversation stayed inside the Scroll View,
- the vertical scrollbar appeared when required,
- the conversation could be scrolled vertically,
- the Question Input remained fixed and accessible,
- the Send button remained fixed and accessible, and
- conversation text no longer extended uncontrollably outside the panel.

A screen recording was used to verify the final scrolling behaviour.

## Milestone

The scrollable accumulated conversation was considered functional after this test.

This completed the scrolling milestone before beginning prompt engineering.

---

# 15. Motivation for Base Prompt Engineering

After dynamic LLM interaction and scrolling were working, the generated responses were evaluated inside the Conversation Panel.

A new usability issue became clear: the default LLM responses could be longer than desirable for an XR text interface.

Although the Scroll View allows longer conversations to be accessed, the goal is not simply to display unlimited text. The AI Learning Companion should normally provide focused and readable responses that are manageable inside the XR interface.

Therefore, an initial base prompt was introduced to control the general behaviour of the AI Learning Companion before implementing the individual Supportive, Directive, and Socratic interaction styles.

## Rationale

The base prompt provides common behaviour that should apply regardless of the later interaction style.

At this stage, the main goals were:

- clear educational responses,
- concise responses by default,
- simple learner-friendly language,
- support for questions from different learning domains, and
- avoidance of unnecessarily long answers.

This base behaviour is separated from the later interaction-style prompts because the Supportive, Directive, and Socratic modes will represent different educational interaction behaviours.

---

# 16. Separation of Prompt Configuration

A dedicated prompt folder was created inside the Node.js backend.

The backend structure was extended to include:

XR-LLM-Backend  
├── server.js  
└── prompts  
    └── basePrompt.js

The first prompt configuration was stored in:

`prompts/basePrompt.js`

The prompt was intentionally separated from both the Unity C# code and the main backend API logic.

## Technical Responsibilities

The current implementation separates responsibilities as follows:

- Unity and C# manage the XR interface and learner interaction.
- `LLMManager.cs` sends learner questions to the backend and receives responses.
- Node.js and JavaScript manage the backend communication with the LLM service.
- `basePrompt.js` defines the common behavioural instructions for the AI Learning Companion.

## Rationale

Prompt design is an important part of the prototype and will later be used to implement different educational interaction styles.

Keeping prompt configurations separate makes them easier to:

- modify,
- test,
- compare,
- version,
- document, and
- extend without changing the main Unity interaction implementation.

The planned prompt structure can later be extended with separate configurations for Supportive, Directive, and Socratic interaction styles.

This separation is a technical implementation decision rather than a literature-derived requirement.

---

# 17. Base Prompt Version 1

The first base prompt was implemented in `basePrompt.js`.

The prompt defines the system as an AI Learning Companion operating in an XR learning environment.

The initial behavioural guidelines instruct the companion to:

- answer the learner's question directly,
- use simple, clear, and learner-friendly language,
- keep responses concise by default,
- normally respond in approximately 2 to 4 short sentences,
- provide longer explanations when the learner asks for more detail or when the topic requires it,
- use bullet points or steps only when they improve understanding,
- support questions from different learning domains rather than restricting the learner to one subject,
- focus on helping the learner understand rather than producing unnecessarily long responses, and
- gently guide clearly unrelated conversation back toward a learning-focused interaction.

The base prompt does not currently define Supportive, Directive, or Socratic behaviour.

Those interaction styles will be implemented separately in a later development stage.

---

# 18. Rationale for the Initial Response-Length Constraint

Base Prompt Version 1 instructs the companion to normally respond in approximately 2 to 4 short sentences.

This is currently a **researcher/UX design choice**.

It is not being presented as a literature-derived pedagogical requirement.

The initial reason for introducing this constraint was practical. During prototype testing, unrestricted LLM responses could become unnecessarily long for the XR Conversation Panel.

The purpose of the constraint is therefore to improve the initial readability and manageability of text-based interaction in the current XR interface.

The prompt still allows longer explanations when:

- the learner explicitly requests more detail, or
- the topic requires additional explanation.

The response-length guideline can later be refined based on further testing, pilot feedback, and the requirements of the different interaction styles.

---

# 19. Connecting the Base Prompt to the Backend

After creating `basePrompt.js`, the prompt configuration was connected to the existing Node.js backend.

The prompt was imported into `server.js` using:

`const basePrompt = require("./prompts/basePrompt");`

The existing LLM request was then updated so that the base prompt is passed as the behavioural instruction while the learner's dynamically entered question remains the input.

The request therefore separates two responsibilities:

- `instructions` defines how the AI Learning Companion should behave.
- `input` contains the learner's actual question.

Conceptually, the interaction now follows:

`Base Prompt + Learner Question -> LLM -> Generated Educational Response`

## Rationale

Separating behavioural instructions from learner input allows the learner's question to remain fully dynamic while maintaining consistent companion behaviour.

This structure also prepares the backend for later selection between different educational interaction-style prompts.

---

# 20. Backend Restart and Prompt Activation

After connecting `basePrompt.js` to `server.js`, the Node.js backend was restarted so that the updated configuration would be loaded.

The previous backend process was stopped and the server was started again using:

`node server.js`

The backend successfully reported:

`XR Learning Companion backend running on port 3000`

The Unity prototype was then used to test whether the new base prompt affected the generated responses.

This confirmed that the prompt configuration was not only stored in a separate file but was actively being used by the LLM request.

---

# 21. Base Prompt Version 1 Validation Tests

Base Prompt Version 1 was tested with multiple learner questions before considering the initial prompt-engineering milestone complete.

The purpose was to check whether the companion could remain concise and educational across different topics and question types.

## Test 1: Machine Learning

Learner question:

`What is machine learning?`

### Result

The companion provided a short explanation of machine learning and included a simple example.

The response remained focused on the learner's question and did not produce the longer unrestricted response style observed earlier.

The answer was approximately within the intended short-response range.

### Status

Successful.

---

## Test 2: Photosynthesis

Learner question:

`Explain photosynthesis.`

### Result

The companion provided a concise educational explanation while still including useful supporting information.

This test showed that the response-length instruction did not reduce the answer to an unhelpful one-line response.

The conversation also remained available in the Scroll View together with the earlier interaction.

### Status

Successful.

---

## Test 3: Climate Change

Learner question:

`Why does climate change happen, and how does it affect people?`

### Purpose

This question was intentionally more complex because it contains two related requirements:

1. explain why climate change happens, and
2. explain how it affects people.

### Result

The companion addressed both parts of the question.

The response explained the role of human activities and greenhouse gases and also described effects such as temperature increase, extreme weather, health risks, food-related impacts, and displacement.

Despite the multi-part question, the response remained relatively concise.

### Status

Successful.

---

# 22. Initial Evaluation of Base Prompt Version 1

The three initial tests covered:

- a general conceptual question,
- an explanatory science question, and
- a more complex multi-part question.

Across these tests, Base Prompt Version 1 demonstrated the intended initial behaviour.

Observed behaviour included:

- shorter responses than the earlier unrestricted responses,
- clear educational explanations,
- support for different learning topics,
- concise responses for relatively simple questions, and
- sufficient information for a more complex multi-part question.

Based on these initial development tests, Base Prompt Version 1 is considered a successful first implementation.

However, it is **not considered the final prompt**.

The prompt may need further refinement after:

- additional development testing,
- pilot testing,
- learner feedback, and
- implementation of the Supportive, Directive, and Socratic interaction styles.
  
---

# 23. Current Technical Architecture

At the end of this development stage, the working interaction can be described as:

Learner  
↓  
Question Input in XR  
↓  
Unity / `LLMManager.cs`  
↓  
Node.js Backend  
↓  
Base Prompt + Learner Question  
↓  
OpenAI LLM  
↓  
Backend Response  
↓  
Unity  
↓  
Scrollable Conversation Panel

The XR application is primarily developed using Unity and C#.

The backend and prompt-management layer are implemented using Node.js and JavaScript.

These technologies have different responsibilities in the prototype.

C# manages the XR application and interaction layer, while JavaScript is currently used for backend LLM communication and prompt management.

The project is not intended to compare programming languages. This architecture is an implementation decision supporting the AI Learning Companion prototype.

---

# 24. Current Working State

At the end of this development period, the following functionality was working:

- the XR learning environment,
- the AI companion/avatar in the environment,
- the World Space Conversation Panel,
- panel grab and movement in Quest,
- learner Question Input,
- Send button,
- desktop keyboard text input,
- Meta Quest system keyboard text input,
- dynamic learner-entered questions,
- Unity-to-backend communication,
- Node.js backend,
- backend-to-LLM communication,
- dynamically generated LLM responses,
- LLM responses displayed inside the Conversation Panel,
- multiple visible learner-companion turns during the current session,
- vertically scrollable conversation content,
- fixed and accessible Question Input and Send controls,
- separate prompt configuration through `basePrompt.js`,
- Base Prompt Version 1,
- concise learning-focused response behaviour, and
- successful initial prompt validation across multiple learning topics.
  
---

# 25. Current Limitations

Several important functions are intentionally still incomplete.

## Conversational Context

Previous learner-companion turns are currently visible in the Unity interface, but the LLM does not yet receive the complete previous conversation as context.

Therefore:

**Visible conversation history is not yet equivalent to LLM conversational memory.**

This is the immediate next technical issue to address.

## Persistent Chat History

The current conversation is not yet stored as a persistent ChatGPT-like chat history.

Closing or resetting the session does not yet provide a structured system for reopening previous chats.

## Multiple Chats

There is currently no `New Chat` function.

A learner cannot yet create multiple separate conversation sessions and later reopen them.

## Multiple Users

User or participant separation such as `User 1`, `User 2`, etc. has not yet been implemented.

## Interaction Styles

The following planned modes are not yet implemented:

- Supportive
- Directive
- Socratic

The current Base Prompt provides only the common initial behaviour of the AI Learning Companion.

## Quest-to-Backend LLM Communication

The current Unity Editor configuration uses:

`http://localhost:3000/ask`

This works on the development computer.

A Quest device running the application directly cannot use the laptop backend through the same `localhost` address.

Quest-to-backend networking therefore remains to be configured and tested.

## Voice Interaction

Voice input and spoken AI responses have not yet been implemented.

## Avatar Response Behaviour

The avatar is not yet synchronized with generated speech or conversational behaviour.

---

# 26. Planned Multi-User and Multi-Chat History Architecture

A later development goal is to introduce a persistent conversation system inspired by familiar chat-history interfaces.

The planned conceptual structure is:

User 1  
├── Chat 1  
├── Chat 2  
└── Chat 3  

User 2  
├── Chat 1  
└── Chat 2

Each user or participant should eventually be able to:

- start a new chat,
- maintain multiple separate conversations,
- see a list of previous chats,
- reopen an earlier conversation, and
- continue the appropriate conversation context.

Each chat should eventually contain information such as:

- user or participant identifier,
- chat/session identifier,
- chat title,
- timestamps, and
- learner and companion message turns.

## Research Consideration

For evaluation purposes, labels such as `User 1` and `User 2` can represent pseudonymous participant identifiers rather than requiring personal identity information.

Separating conversations can also prevent unrelated learning topics from being mixed into the same conversational context.

The conversation records may later support analysis of learner-companion interaction, subject to the appropriate study design and data-handling decisions.

This architecture is currently planned but has not yet been implemented.

---

# 27. Next Development Steps

The planned development sequence after this milestone is:

1. implement actual conversational context so that the LLM can use previous turns within the same chat,
2. implement a `New Chat` function,
3. introduce persistent chat/session storage,
4. support multiple chats for each user or participant,
5. create a visible chat-history interface,
6. implement separate Supportive, Directive, and Socratic prompt configurations,
7. test LLM backend connectivity directly from the Meta Quest device,
8. investigate voice-based learner interaction,
9. generate spoken AI responses, and
10. later connect AI responses with appropriate avatar speech and behaviour.

The immediate next technical priority is **conversational context**.

This will move the prototype from simply displaying previous turns toward allowing the AI Learning Companion to understand and respond using the earlier dialogue within the same conversation.

---

# 28. Development Summary

From 19 September to 22 September 2026, the prototype progressed from an initial LLM integration toward a functional text-based AI Learning Companion.

The learner can now enter a real question through the conversation interface, send the question dynamically from Unity to a Node.js backend, receive an LLM-generated response, and view the response inside the XR Conversation Panel.

The text-input workflow was also verified with the Meta Quest system keyboard.

The conversation interface was extended so that multiple learner-companion turns remain visible during the current session. A Scroll View was then introduced to keep longer accumulated conversations readable while preserving access to the Question Input and Send button.

After the basic conversational pipeline was stable, prompt engineering was introduced.

A separate `basePrompt.js` configuration was created in the backend and connected to the LLM request. This introduced common AI Learning Companion behaviour without yet implementing the planned Supportive, Directive, or Socratic interaction styles.

Base Prompt Version 1 was tested using questions about machine learning, photosynthesis, and climate change. The initial tests showed that the companion could provide concise educational responses across different topics while still providing sufficient information for a more complex question.

The response-length guideline is currently treated as a researcher/UX design choice and not as a literature-derived pedagogical requirement.

At the end of this development period, the prototype supports dynamic LLM interaction, Quest text input, visible in-session conversation accumulation, scrolling, and initial base prompt control.

The next development stage will focus on actual conversational context, followed by persistent multi-chat and multi-user conversation history.

---
