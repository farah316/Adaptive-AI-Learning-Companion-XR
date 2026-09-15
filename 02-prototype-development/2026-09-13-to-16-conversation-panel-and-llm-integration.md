# Conversation Panel and Initial LLM Integration

## Development Period

13–16 September 2026

## Development Objective

The purpose of this development stage was to prepare the XR prototype for
communication between the learner and the AI Learning Companion.

The work was divided into two main parts:

1. preparing the Conversation Panel inside the XR environment, and
2. beginning the technical integration between Unity and the OpenAI API.

At this stage, the focus was on establishing the basic infrastructure before
implementing the complete conversational interaction.

---

# 13-14 September 2026 - Conversation Panel Development

## Purpose

A Conversation Panel was prepared inside the XR learning environment to provide
a visible interface between the learner and the AI Learning Companion.

The panel is intended to support the future conversational interaction where:

- the learner can provide a question,
- the question can be sent to the LLM,
- the AI Learning Companion can generate a response, and
- the generated response can be displayed back to the learner inside XR.

The panel is therefore intended to become the main text-based communication
interface between the learner and the AI companion.

## Implementation

A `ConversationPanel` GameObject was added and positioned inside the existing XR
learning environment.

The panel was placed near the AI companion so that the conversational interface
and the virtual character appear as parts of the same learning experience.

The panel was configured as part of the Unity scene and prepared for later
connection with the LLM communication system.

## Current State

At the end of this stage:

- the XR environment was already functional,
- the AI companion/avatar was present,
- the Conversation Panel was present in the scene,
- the interface was prepared for future learner-companion communication,
- no real LLM-generated response was connected to the panel yet.

This separation was intentional. The user interface was prepared before
connecting it to an external LLM service.

---

# 15-16 September 2026 - Beginning LLM Integration

## Objective

The next development step was to begin connecting the Unity XR prototype with
a Large Language Model (LLM).

The intended architecture is:

`Learner -> XR Conversation Panel -> Unity -> LLM API -> Unity -> Conversation Panel -> AI Learning Companion`

The final AI Learning Companion is intended to support broad educational
conversation rather than being restricted to one specific academic subject.

The participant group used later for evaluation may include first-year software
students, but the technical conversational capability itself is not intended to
be limited only to software-related questions.

---

# OpenAI API Selection

OpenAI's API platform was selected as the initial LLM service for prototype
development.

The purpose of using the API is to allow the Unity application to send learner
questions to an external language model and receive dynamically generated
responses.

This provides the technical foundation required for the later implementation of
the educational interaction behaviours investigated in the thesis.

These will include:

- Supportive interaction,
- Directive interaction, and
- Socratic interaction.

The initial integration is intentionally being developed as a general
question-answering connection first.

The educational interaction logic will be added after the basic Unity-to-LLM
communication has been verified.

---

# OpenAI API Account and Billing Setup

The OpenAI API platform was configured for prototype development.

An initial prepaid balance of:

**USD 10.00**

was added to the API account.

This amount represents prepaid API credit and should not be interpreted as
USD 10.00 of API usage.

Actual API usage costs will be tracked separately as development and testing
continue.

The API billing system is separate from a normal ChatGPT subscription. The API
is billed according to API usage and the model used.

---

# API Project and Key Configuration

The following configuration was used during the initial setup:

| Setting | Configuration |
|---|---|
| API Platform | OpenAI API |
| Project | Default project |
| API Key Name | XR Learning Companion Development |
| Permission | All |
| Expiration | Custom |
| Expiration Period | 140 days |
| Initial Prepaid Credit | USD 10.00 |

The API key was created specifically for the XR Learning Companion development
work.

The 140-day expiration period was selected so that the development key remains
available during the planned thesis development and evaluation period while
still having a defined expiration date.

---

# API Key Security

The secret API key was intentionally NOT stored directly inside the Unity C#
source code.

It was also not added to the GitHub repository.

Instead, a Windows User Environment Variable was created:

`OPENAI_API_KEY`

The actual secret value is not documented in this repository.

This approach was used to reduce the risk of accidentally exposing the API key
through source code or GitHub commits.

---

# Unity LLM Manager

A new script was created at:

`Assets/AI_Companion/Scripts/LLMManager.cs`

A corresponding GameObject named:

`LLMManager`

was also created in the Unity scene.

The `LLMManager.cs` script was attached to this GameObject.

The responsibility of this component will gradually expand to include:

- accessing the API configuration,
- sending learner questions to the LLM,
- receiving generated responses,
- managing communication errors,
- and later passing responses to the XR Conversation Panel.

---

# First API Key Detection Attempt

The initial implementation attempted to retrieve the key using:

```csharp
string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
