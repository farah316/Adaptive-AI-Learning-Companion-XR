# Iteration 26 — User-Controlled Task Activation and Context-Aware AI Interaction

## Context and Motivation

The revised in-XR Task Panel documented in Iteration 25 presented six optional learning activities and an introductory instruction page. However, displaying a scenario did not make that scenario available to the LLM. Learners therefore needed to restate contextual details verbally or in text, which could make short questions and follow-up discussion unnecessarily difficult.

This iteration introduces **explicit, optional task activation**. Merely browsing the panel does not change the AI context. The learner decides when a displayed activity should inform the AI's responses, and can return to unrestricted conversation at any time.

## Design Objectives

- Keep the introductory panel informational rather than actionable.
- Preserve six optional tasks and existing Previous/Next navigation.
- Activate a scenario only after the learner selects **Use This Task**.
- Allow the same button to become **End This Task** for deactivation.
- Keep the activated scenario available across follow-up turns.
- Allow unrelated questions even when a task is active.
- Replace the active scenario when another task is explicitly selected.
- Preserve Text/Voice, Manual/Adaptive tutoring, avatar speech, and existing conversation logging.

## Unity Interface Implementation

Within `TaskCanvas > TaskGuidancePanel`, the existing `NextButton` was duplicated and renamed `UseThisTaskButton`. Its child TextMeshPro label was changed to **Use This Task**, and its inherited On Click event list was cleared. The button was positioned between Previous and Next at the bottom of the panel, using a bottom-centre anchor, Pos X `0`, Pos Y `40`, Width `180`, and Height `50` during setup.

The `TaskGuidanceManager` component received references to `UseThisTaskButton` and its TextMeshPro label. The introductory page is index `0`; task activities occupy indices `1` through `6`. The activation button is hidden on index `0` and displayed on the task pages.

## Task State and Button Behaviour

`TaskGuidanceManager.cs` maintains two distinct indices:

- `currentTaskIndex`: the page currently displayed in the panel.
- `activeTaskIndex`: the task whose context has been explicitly activated, or `-1` when none is active.

The Previous/Next controls change the displayed index only. `ToggleCurrentTask()` activates the displayed task, or deactivates it if it is already active. `UpdateTaskButton()` changes the visible label between **Use This Task** and **End This Task**. The `ActiveTaskContext` property returns the active task's text, or an empty string when no task is active.

The introduction page hides the activation button using the current page index, without automatically clearing an already active task. Thus browsing back to the instructions does not silently change conversation state.

## Unity-to-Backend Request Integration

In `LLMManager.cs`, a `TaskGuidanceManager` reference was added and assigned to the `TaskGuidancePanel` component in the Unity Inspector. The serialized conversation request was extended with `activeTaskContext`, populated from `taskGuidanceManager.ActiveTaskContext` or an empty string when the reference/context is unavailable.

The existing request continues to include conversation messages and tutoring mode/style information. The new context is an additional request field rather than a replacement for conversation history.

```text
Learner browses Task Panel
    -> learner clicks Use This Task
    -> TaskGuidanceManager stores activeTaskIndex
    -> LLMManager reads ActiveTaskContext for each message
    -> Unity sends /ask request with activeTaskContext and messages
    -> Node.js backend constructs task-aware LLM instructions
    -> LLM response returns through the existing Unity/avatar pipeline
```

## Backend Prompt Integration

In `server.js`, the `/ask` handler reads `req.body.activeTaskContext || ""`. When non-empty, it constructs supplementary task instructions containing the selected scenario. These instructions ask the LLM to interpret task-related short/follow-up questions using the scenario and conversation history, while permitting unrelated questions and avoiding unsolicited discussion of the task.

The supplementary instructions are combined with the existing base and active tutoring-style prompts. Existing Adaptive style selection remains separate from the task-selection mechanism.

**Design distinction:** task context is user-controlled background information; it is not an instruction that every learner message must concern that task.

## Headset and Backend Verification

Testing in the Meta Quest 3S and Node.js terminal provided the following observations:

| Test | Observed result |
| --- | --- |
| Activate Data Security task | University chatbot scenario included in backend request; relevant response returned |
| Task-related follow-up | AI continued discussing data protection without the full scenario being repeated |
| Adaptive tutoring | Logs showed Directive and Socratic styles selected in separate exchanges |
| Ask unrelated photography question | AI gave photography guidance rather than forcing the university scenario |
| Activate Social Media Privacy task | Backend request contained Task 3 scenario; Socratic response addressed tracking and privacy |
| Voice response | Terminal reported successful TTS generation for tested requests |
| Button toggle | Unity test confirmed label changed between Use This Task and End This Task |

These checks establish observed functional behaviour, not measured improvements in learning outcomes. The photography response alone does not prove that task context was cleared internally, because prior conversation history remained available.

## Limitations and Further Refinement

- Existing conversation history may still include earlier task discussions after a task is deactivated or replaced; stronger task-boundary handling may be needed to avoid contextual carryover.
- Active task state is not documented as automatically resetting at a new participant session. This should be checked or implemented before treating participant sessions as fully isolated.
- The request field is demonstrated in backend logs; no new task-specific SQLite schema or analytics field was established in this iteration.
- The feature was added after the initial six evaluation sessions. Do not attribute this functionality to participants who used the earlier prototype.
- Formal usability and educational impact of this refinement require separate evaluation evidence.

## Result

The Task Panel evolved from a display-only guidance interface into an **optional, user-controlled context source** for the LLM. Learners can activate a task, ask concise follow-up questions, browse other tasks without immediately switching context, and continue unrelated conversation. Existing XR conversational and tutoring mechanisms were retained.

**Status:** Implemented and functionally tested in the Meta Quest 3S; identified context-boundary and session-reset limitations remain.
