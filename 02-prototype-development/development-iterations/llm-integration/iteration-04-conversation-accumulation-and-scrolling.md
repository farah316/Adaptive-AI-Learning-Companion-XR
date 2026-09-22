# Iteration 04 - Conversation Accumulation and Scrollable Conversation

## Development Period

19-22 September 2026

## Objective

After establishing dynamic LLM communication in Iteration 03, the next objective was to improve conversation continuity inside the XR Conversation Panel.

Two related problems were addressed in this iteration:

1. previous learner-companion turns were being replaced by each new interaction, and
2. preserving multiple turns caused the conversation text to become larger than the available panel area.

The iteration therefore introduced:

- visible in-session conversation accumulation, and
- a scrollable conversation area.

---

## Starting Point

At the end of Iteration 03, the learner could dynamically enter a question and receive a generated response.

However, the displayed text was assigned directly to `ConversationText`.

Conceptually, the behaviour was:

Question 1  
→ Answer 1 displayed

Question 2  
→ Answer 1 removed  
→ Answer 2 displayed

This meant that the interface behaved as a single-response display rather than an ongoing conversation.

For a conversational AI learning companion, it was useful for the learner to be able to see previous exchanges during the same session.

---

## Conversation Accumulation

The conversation-display logic was modified so that previous learner and companion messages remain visible when a new interaction is added.

A conversation-history string is used to accumulate the visible dialogue.

The interface can therefore display a sequence such as:

Learner: Question 1

Companion: Answer 1

Learner: Question 2

Companion: Answer 2

This provides visible continuity within the current session.

---

## Conversation Accumulation Code Snapshot

The following code snapshot represents the verified change used to append the generated companion response to the existing visible conversation history.

```csharp
// Add companion response to conversation history
conversationHistory +=
    "Companion: " + response.answer +
    "\n\n";

conversationText.text =
    conversationHistory;

Debug.Log(
    "LLM response received successfully."
);
```

The error-response path was also changed so that an error message could be added to the existing conversation instead of replacing the complete visible history.

```csharp
conversationHistory +=
    "Companion: Sorry, I could not get a response." +
    "\n\n";

conversationText.text =
    conversationHistory;
```

These snippets document the verified conversation-accumulation changes from this development stage.

The complete `LLMManager.cs` file is not reproduced here because the purpose of this iteration record is to preserve the significant code change rather than reconstruct unverified surrounding code.

---

## Important Distinction: Visible History vs LLM Context

The conversation accumulation implemented in this iteration changes what the learner can see in the Unity interface.

It does **not yet mean that the LLM receives the previous conversation turns**.

The current distinction is:

**Visible conversation history**

Unity preserves and displays previous learner-companion messages.

**Conversational context**

The LLM receives relevant previous messages and can use them when generating the next response.

Only the first behaviour has been implemented at this stage.

Therefore, the prototype should not yet be described as having full conversational memory.

Actual conversational context is planned for a later iteration.

---

## New UI Problem

After conversation accumulation was introduced, the amount of text inside the Conversation Panel increased.

With several learner-companion turns or longer responses, the text could exceed the usable conversation area.

The Question Input and Send button also needed to remain accessible while the learner reviewed earlier dialogue.

Simply allowing the text object to continue expanding was therefore not sufficient.

A scrollable conversation area was introduced.

---

## Scroll View Implementation

A Unity Scroll View was added to the existing `ConversationCanvas`.

The existing `ConversationText` object was moved inside the Scroll View.

The resulting hierarchy became:

```text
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
```

The important structural change was:

```text
Scroll View
└── Viewport
    └── Content
        └── ConversationText
```

The existing conversation text was reused rather than creating a separate duplicate text display.

---

## Scroll View Configuration

During development, the Scroll View was configured to provide a fixed visible conversation region while allowing the underlying content to grow vertically.

The Scroll View was approximately configured with:

- Width: 750
- Height: 300
- Position Y: 25

These values describe the development configuration and may be refined later if the interface design changes.

Vertical scrolling was enabled and successfully tested.

---

## Content Configuration

The `Content` object was configured with a top-aligned horizontal stretch.

The RectTransform used:

- Anchor Min X: 0
- Anchor Min Y: 1
- Anchor Max X: 1
- Anchor Max Y: 1
- Pivot X: 0
- Pivot Y: 1

A `Content Size Fitter` was added with:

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

---

## ConversationText Configuration

`ConversationText` was placed under the `Content` object.

Its RectTransform was configured using a top-aligned horizontal stretch.

The approximate anchor configuration was:

- Anchor Min X: 0
- Anchor Min Y: 1
- Anchor Max X: 1
- Anchor Max Y: 1
- Pivot X: 0.5
- Pivot Y: 1

A `Content Size Fitter` was configured with:

- Horizontal Fit: Unconstrained
- Vertical Fit: Preferred Size

Text wrapping remained enabled so that generated responses could wrap within the available conversation width.

---

## Why Content Size Fitter Was Used

The amount of conversation text changes dynamically.

A fixed-height content area would not correctly represent an increasing number of conversation turns.

Using preferred vertical sizing allows the content area to grow according to the text.

The Scroll View then provides a fixed viewing window over that larger content area.

Conceptually:

```text
Conversation grows vertically
        ↓
Content height increases
        ↓
Viewport remains fixed
        ↓
Learner scrolls through earlier dialogue
```

This is a UI implementation decision intended to support readable accumulated conversation inside the XR panel.

---

## Interaction Layout Decision

The scrollable area contains the conversation history, while the learner-input controls remain outside the scrolling content.

Therefore:

- conversation messages can move vertically,
- the Question Input remains fixed, and
- the Send button remains fixed.

This prevents the primary interaction controls from disappearing when the learner scrolls through a longer conversation.

---

## Scroll View Validation

The implementation was tested with multiple accumulated learner-companion turns.

A screen recording was used to inspect the final behaviour.

The test confirmed that:

- previous conversation turns remained visible,
- conversation content stayed within the intended Scroll View area,
- the vertical scrollbar appeared when the content became larger,
- the conversation could be scrolled vertically,
- the Question Input remained accessible,
- the Send button remained accessible, and
- the text no longer extended uncontrollably outside the conversation area.

---

## Result

The prototype progressed from a single-response display to a scrollable visible conversation.

The interaction now conceptually behaves as:

```text
Learner Question 1
↓
Companion Answer 1
↓
Learner Question 2
↓
Companion Answer 2
↓
Conversation grows
↓
Scroll View allows earlier turns to be reviewed
```

This completed the initial scrolling milestone.

---

## Design Rationale

Conversation accumulation was introduced because the prototype is intended to support conversational learner-AI interaction rather than isolated question-answer exchanges.

Scrolling was introduced because accumulated conversation can exceed the physical display area of the XR Conversation Panel.

Keeping the input controls fixed while the conversation scrolls allows the learner to continue interacting without losing access to the primary controls.

These are currently researcher/interface design and technical implementation decisions.

They should not be presented as direct findings from the literature unless separately supported by literature evidence.

---

## Current Limitations

This iteration preserves conversation only at the visible interface level during the current session.

It does not yet provide:

- persistent conversation storage,
- multiple saved chats,
- a New Chat function,
- separate user histories,
- reopening of previous chats, or
- full previous-turn context for the LLM.

These functions require additional conversation/session architecture.

---

## Status

**Multiple visible conversation turns:** Working

**Conversation accumulation during current session:** Working

**Vertical conversation scrolling:** Working

**Question Input remains accessible:** Working

**Send button remains accessible:** Working

**Previous turns sent to LLM as context:** Not yet implemented

**Persistent conversation history:** Not yet implemented

**Multiple saved chats:** Not yet implemented

**Multiple user histories:** Not yet implemented

---

## Next Iteration

After the conversation interface became scrollable and capable of displaying multiple turns, attention moved to controlling the behaviour and response length of the AI Learning Companion.

The next iteration introduced:

- a separate prompt configuration file,
- Base Prompt Version 1,
- concise learner-friendly response guidance,
- broad-domain learning support, and
- initial prompt validation using questions from different learning topics.

This became **Iteration 05 - Base Prompt Engineering Version 1**.
