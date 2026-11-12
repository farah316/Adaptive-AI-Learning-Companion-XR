# Iteration 26: User-Controlled Task Activation and Context-Aware AI Interaction

## 1. Overview

This iteration focused on improving the connection between the Task Guidance Panel and the LLM-based AI learning companion in the XR environment.

During the final user evaluation phase, the researcher identified a practical interaction problem: learners were required to manually explain the learning-task scenario to the AI companion before asking questions related to that scenario.

Although the scenario was already displayed in the Unity Task Guidance Panel, this information was not automatically available to the LLM. Consequently, the AI could not reliably interpret scenario-specific questions unless the learner provided sufficient background information.

To address this limitation, a user-controlled task activation mechanism was introduced. Learners could activate a scenario by selecting **"Use This Task"**, allowing the application to automatically transmit the complete task context to the backend.

The AI could then use the scenario as background information when responding to relevant questions and follow-up questions.

The implementation preserved the existing tutoring styles, adaptive interaction, voice and text communication, and general conversational functionality.

This iteration represents an evaluation-phase refinement informed by researcher observation and subsequent technical testing.

---

## 2. Context and Motivation

### 2.1 Researcher Observation During Final User Evaluation

During the final user evaluation process, the researcher observed that interacting with the task-based AI companion could require unnecessary explanatory effort.

The Task Guidance Panel presented different learning scenarios, including data security, AI in healthcare, social media privacy, and ethical decision-making.

However, learners needed to communicate the relevant scenario to the AI before the AI could respond appropriately.

For example, a learner working on the university chatbot privacy scenario might need to explain that the university was considering an AI chatbot that could collect student questions, personal information, and learning history.

Only after providing this information could the learner ask a shorter question such as:

"Should the university collect this information?"

This additional explanation was not necessary for the learner to understand the task, because the scenario was already visible inside the XR application.

The researcher therefore identified a mismatch between the information presented in the interface and the contextual information available to the AI.

### 2.2 Practical Challenges of Voluntary Participation

The researcher also considered the practical constraints associated with voluntary user evaluation.

Participants were contributing their time voluntarily, and the evaluation involved several activities and interaction conditions.

Requiring participants to repeatedly describe lengthy scenarios could increase the time needed to complete an interaction and introduce additional effort unrelated to the learning objective.

This concern was particularly relevant to voice-based interaction, where explaining a complete scenario verbally could be more demanding than asking a short question.

These considerations motivated a design refinement intended to reduce unnecessary interaction steps.

Importantly, the researcher identified this issue through observation and practical reflection. The iteration was not based on a separate quantitative measurement of scenario-explanation time.

### 2.3 Identified Design Problem

The original implementation had two separate sources of information:

- The Task Guidance Panel displayed learning scenarios inside Unity.
- The LLM processed learner questions through the Node.js backend.

However, the active learning scenario was not automatically transferred between these components.

This meant that the learner effectively acted as the connection between the visible scenario and the AI's conversational understanding.

The central design problem was therefore:

**How can the AI companion receive the relevant learning-task context automatically while allowing learners to remain in control of which task they want to discuss?**

---

## 3. Design Objectives

The following objectives guided the refinement:

1. Reduce the need for learners to manually repeat complete task scenarios.
2. Enable the AI to understand short, scenario-related questions.
3. Support relevant follow-up questions using the selected task context.
4. Preserve learner control over task activation and deactivation.
5. Separate task browsing from task activation.
6. Maintain unrestricted conversation when no task is active.
7. Preserve the existing Supportive, Directive, and Socratic tutoring styles.
8. Maintain compatibility with Manual and Adaptive interaction modes.
9. Avoid unnecessary changes to the existing Unity-to-backend architecture.
10. Improve the clarity of the Task Guidance Panel interface.

---

## 4. Design Decisions and Justification

### 4.1 Separating Task Browsing from Task Activation

**Problem**

The existing Previous and Next buttons allowed learners to browse learning activities.

However, automatically changing the AI's context whenever the displayed task changed could interfere with an ongoing conversation.

For example, a learner might browse another scenario without intending to stop discussing the currently active task.

**Design Decision**

Task navigation and task activation were implemented as separate actions.

The displayed page is controlled through `currentTaskIndex`, while the active AI learning context is controlled through `activeTaskIndex`.

**Justification**

This separation allows learners to explore the available scenarios without automatically changing the AI's conversational context.

It also provides explicit control over which learning scenario the AI should consider.

### 4.2 Introducing the "Use This Task" Button

**Problem**

The original interface did not provide an explicit mechanism for communicating the selected learning scenario to the AI.

**Design Decision**

A new **"Use This Task"** button was added to the Task Guidance Panel.

The button activates the currently displayed learning task.

**Justification**

Explicit activation provides a simple and understandable interaction mechanism.

The learner does not need to repeat the scenario verbally or through text, while the application does not automatically assume that browsing a task means selecting it.

### 4.3 Using the Same Button to End a Task

**Problem**

Learners also needed a way to stop using the active scenario and return to general conversation.

Adding a separate deactivation control would increase the number of interface elements.

**Design Decision**

The same button changes its label to **"End This Task"** when the displayed task is active.

Selecting it deactivates that task.

**Justification**

A single activation/deactivation control reduces interface complexity and keeps the task-management interaction consistent.

### 4.4 Automatically Transferring the Scenario to the LLM

**Problem**

The LLM could not directly access the scenario text displayed in Unity.

**Design Decision**

The active task scenario was added to the existing Unity-to-backend request as `activeTaskContext`.

**Justification**

The scenario could be transmitted through the existing request pipeline without introducing a separate task-management service.

This approach reused the existing communication architecture while extending its contextual capabilities.

### 4.5 Preserving Free Conversation and Tutoring Styles

**Problem**

Automatically providing a scenario could cause the AI to focus on the task even when the learner wanted to discuss an unrelated subject.

It could also interfere with the existing tutoring-style instructions.

**Design Decision**

The backend treats the activated scenario as optional background information rather than a mandatory topic.

The active task instructions are combined with the existing base prompt and selected tutoring-style prompt.

**Justification**

The purpose of the feature is to support contextual understanding, not to restrict the learner's questions.

The learner can therefore ask scenario-related questions or discuss unrelated topics without being forced into a specific activity.

---

## 5. Unity Interface Implementation

### 5.1 Task Guidance Panel Structure

The existing Task Guidance Panel was retained.

It contained an introductory instruction page and six learning activities.

The activities covered:

1. Data Security and Ethical Decision-Making
2. AI in Healthcare
3. Social Media Privacy
4. General Conversation
5. Would You Rather
6. AI-Generated Content

The introductory page explained how to use the panel.

The Previous and Next buttons continued to control navigation between the pages.

### 5.2 Creating the Task Activation Button

A new button was created by duplicating the existing `NextButton` in Unity.

The duplicated button was renamed:

`UseThisTaskButton`

It was positioned centrally between the existing navigation controls.

The button was configured with the following Rect Transform settings:

| Property | Value |
|---|---|
| Anchor | Bottom Center |
| Position X | 0 |
| Position Y | 40 |
| Width | 240 |
| Height | 50 |

The button used a blue visual appearance and a TextMeshPro label.

The `On Click()` event was left unassigned in the Inspector because its behaviour was registered programmatically.

This avoided the need to maintain duplicate event assignments in the Inspector and script.

### 5.3 Refining the Introductory Page

During final interface refinement, another small usability issue was identified.

The **"Use This Task"** button appeared on the introductory instruction page, even though that page did not contain a learning activity.

This could incorrectly suggest that the instructions themselves were a selectable task.

The interface was therefore modified to hide the activation button when the displayed page index was 0.

The button appears when the learner navigates to Task 1 or any subsequent task.

This change improved the distinction between instructional content and actionable learning activities.

---

## 6. TaskGuidanceManager.cs Implementation

The existing `TaskGuidanceManager.cs` script was extended to manage task activation independently of task navigation.

### 6.1 New UI References

The following references were introduced:

```csharp
public Button useThisTaskButton;
public TMP_Text useThisTaskButtonText;
```

These references connect the task-management logic to the Unity button and its visible label.

### 6.2 Tracking the Active Task

A separate variable was introduced:

```csharp
private int activeTaskIndex = -1;
```

The value `-1` represents a state in which no task is active.

This is distinct from `currentTaskIndex`, which identifies the page currently displayed in the Task Guidance Panel.

### 6.3 Exposing the Active Task Context

The following properties provide access to the active scenario:

```csharp
public bool HasActiveTask => activeTaskIndex >= 0;

public int ActiveTaskIndex => activeTaskIndex;

public string ActiveTaskContext =>
    HasActiveTask && tasks != null &&
    activeTaskIndex < tasks.Length
        ? tasks[activeTaskIndex].taskText
        : "";
```

These properties allow other components to determine whether a task is active and retrieve its scenario text.

If no task is active, `ActiveTaskContext` returns an empty string.

### 6.4 Registering the Button Event

The activation button was connected to the task-management method using:

```csharp
useThisTaskButton.onClick.AddListener(ToggleCurrentTask);
```

This event listener was registered during initialization alongside the existing navigation listeners.

### 6.5 Task Activation and Deactivation Logic

The `ToggleCurrentTask()` method manages the active task state.

Its behaviour is:

- If the displayed task is not currently active, activate it.
- If the displayed task is already active, deactivate it.
- If another task was previously active, replace the active context with the newly selected task.

The button label is updated through `UpdateTaskButton()`.

When the displayed task is active, the label becomes:

`End This Task`

Otherwise, the label becomes:

`Use This Task`

This implementation allows task selection without changing the existing navigation mechanism.

### 6.6 Hiding the Button on the Instruction Page

The task-display logic was extended with:

```csharp
if (useThisTaskButton != null)
{
    useThisTaskButton.gameObject.SetActive(
        currentTaskIndex > 0
    );
}
```

The activation control is therefore hidden on the instruction page and visible on the six learning-task pages.

This visibility rule does not automatically deactivate an already active task when the learner returns to the instruction page.

---

## 7. LLMManager.cs Integration

### 7.1 Connecting Task Guidance to the LLM Manager

The existing `LLMManager.cs` script was extended with a reference to the task manager:

```csharp
public TaskGuidanceManager taskGuidanceManager;
```

In the Unity Inspector, the `TaskGuidancePanel` object was assigned to this reference.

This allows the LLM Manager to access the active task context without duplicating the task data.

### 7.2 Extending the Backend Request

The existing conversation request structure was extended with:

```csharp
public string activeTaskContext;
```

When sending a request to the backend, the field is populated using:

```csharp
activeTaskContext = taskGuidanceManager != null
    ? taskGuidanceManager.ActiveTaskContext
    : "",
```

If a learning task is active, the complete scenario is included.

If no task is active, an empty string is transmitted.

### 7.3 Architectural Justification

This implementation was intentionally integrated into the existing conversation request pipeline.

The application did not require a separate API endpoint for task activation.

The existing conversation messages, participant information, interaction modes, and tutoring-style mechanisms could continue operating through the established communication structure.

The refinement therefore extended the system's functionality while limiting architectural disruption.

---

## 8. Node.js Backend Implementation

### 8.1 Receiving the Active Task Context

The existing `/ask` endpoint in `server.js` was extended to read the additional request field:

```javascript
const activeTaskContext =
    req.body.activeTaskContext || "";
```

An empty string indicates that the learner has not activated a task.

### 8.2 Creating Contextual LLM Instructions

The backend constructs additional instructions only when a non-empty task context is received.

The instructions explain that:

- The learner has voluntarily activated a learning task.
- The supplied scenario should be treated as background context.
- Short questions and follow-up questions may refer to that scenario.
- The learner should not need to repeat the complete scenario.
- Unrelated questions should still be answered normally.
- The AI should not begin discussing the scenario without a learner question.
- The selected tutoring style should continue to apply.

This behaviour was designed to maintain contextual relevance without unnecessarily restricting conversation.

### 8.3 Combining Task Context with Existing Prompts

The LLM request was configured to combine the existing prompt components:

```javascript
instructions:
    basePrompt +
    "\n\n" +
    activeStylePrompt +
    "\n\n" +
    taskInstructions
```

The base prompt maintains the AI companion's general behaviour.

The active tutoring-style prompt controls the selected teaching approach.

The task instructions provide the additional scenario information.

This separation was important because task awareness and tutoring style represent different aspects of the interaction.

### 8.4 Preserving Adaptive Tutoring

The task-context implementation did not replace the existing tutoring-style selection logic.

The AI continued to support:

- Supportive tutoring
- Directive tutoring
- Socratic tutoring
- Manual tutoring-style selection
- Adaptive tutoring-style selection

The active scenario provided contextual information, while the tutoring-style instructions continued to guide how the AI responded.

---

## 9. End-to-End Interaction Flow

The updated interaction follows this sequence:

1. The learner opens the Task Guidance Panel in XR.
2. The learner browses the available activities using Previous and Next.
3. The learner selects **"Use This Task"** for a chosen scenario.
4. `TaskGuidanceManager` stores the active task index.
5. The learner asks a question through text or voice.
6. `LLMManager` retrieves the active scenario text.
7. Unity includes `activeTaskContext` in the backend request.
8. The Node.js server receives the learner's message and active task context.
9. The backend combines the base prompt, tutoring-style prompt, and task instructions.
10. The LLM generates a response using the scenario when relevant.
11. The response is returned to Unity.
12. The learner can continue asking follow-up questions, change tasks, or deactivate the current task.

When the learner deactivates the task, subsequent requests contain an empty active-task context.

However, earlier conversation messages may remain in the conversation history.

---

## 10. Functional Testing and Validation

### 10.1 Testing Environment

The refinement was tested using:

- Unity 6.5
- Meta Quest 3S
- Existing XR application
- Node.js backend
- LLM API integration
- Voice and text interaction functionality
- Backend terminal logs

Testing focused on verifying functional behaviour rather than measuring learning outcomes.

### 10.2 Test 1: Task Activation

**Procedure:** Navigate to a learning task and select "Use This Task".

**Expected Result:** The selected task becomes active, and the button label changes to "End This Task".

**Observed Result:** The task activation and button-label changes operated as expected.

**Status:** Passed.

### 10.3 Test 2: Context Transmission

**Procedure:** Activate the Data Security and Ethical Decision-Making scenario and ask a question related to the university chatbot.

**Expected Result:** The backend receives the active scenario without requiring the learner to explain the complete background.

**Observed Result:** Backend logs showed that the task scenario was included in `activeTaskContext`, and the AI generated a contextually relevant response.

**Status:** Passed.

### 10.4 Test 3: Scenario-Based Follow-Up Questions

**Procedure:** Ask short follow-up questions after activating a scenario.

**Expected Result:** The AI interprets the questions using the active scenario and relevant conversation history.

**Observed Result:** The AI produced relevant follow-up responses during functional testing.

**Status:** Passed.

### 10.5 Test 4: Unrelated General Conversation

**Procedure:** End a task and ask an unrelated question about photography.

**Expected Result:** The AI responds normally without forcing the previous learning scenario into the conversation.

**Observed Result:** The AI provided a relevant general response.

**Status:** Passed.

### 10.6 Test 5: Switching Learning Scenarios

**Procedure:** Activate a different learning scenario after working with an earlier task.

**Expected Result:** The newly selected scenario becomes the active task context.

**Observed Result:** Switching between learning scenarios operated during headset testing.

**Status:** Passed.

### 10.7 Test 6: Adaptive Tutoring and Voice Interaction

**Procedure:** Activate the Social Media Privacy scenario, use Adaptive Mode, and ask a question through voice interaction.

**Expected Result:** The backend receives the scenario, selects a tutoring style, and generates an appropriate response.

**Observed Result:** Backend logs showed the active Social Media Privacy scenario, Adaptive Mode, Socratic style selection, and successful TTS audio generation.

**Status:** Passed for the observed backend and interaction functionality.

### 10.8 Test 7: Instruction Page Button Visibility

**Procedure:** Return to the introductory page of the Task Guidance Panel.

**Expected Result:** The task activation button is hidden on the instruction page and appears on the actual learning-task pages.

**Observed Result:** The revised visibility behaviour was confirmed during testing.

**Status:** Passed.

---

## 11. Challenges and Mitigation

### 11.1 Challenge: Manual Scenario Explanation

**Problem:** Learners needed to communicate lengthy task descriptions before asking relevant questions.

**Mitigation:** Introduced automatic scenario transfer through the user-controlled task activation mechanism.

**Outcome:** The AI could receive the selected scenario without requiring the learner to repeat the complete description in each request.

### 11.2 Challenge: Accidental Context Changes

**Problem:** Connecting AI context directly to Previous and Next navigation could change the active scenario unintentionally.

**Mitigation:** Separated the displayed task index from the active task index.

**Outcome:** Learners could browse scenarios independently of task activation.

### 11.3 Challenge: Preserving Existing AI Functionality

**Problem:** Adding task-specific instructions could interfere with general conversation or tutoring-style selection.

**Mitigation:** Added optional task instructions to the existing prompt composition without replacing the base prompt or tutoring-style prompt.

**Outcome:** Task-related interaction and general conversation continued functioning during testing.

### 11.4 Challenge: Instruction Page Usability

**Problem:** The activation button initially appeared on the introductory page.

**Mitigation:** Restricted button visibility to actual learning-task pages.

**Outcome:** The interface no longer presented the introductory instructions as an activatable task.

### 11.5 Challenge: Conversation History Carryover

**Problem:** Previous task-related messages may remain in conversation history after task deactivation or switching.

**Current State:** The active task context changes correctly, but historical messages are not automatically separated by task.

**Proposed Mitigation:** Introduce explicit task boundaries or task-specific context filtering in a future iteration.

### 11.6 Challenge: Participant Session Isolation

**Problem:** The task activation state is not automatically reset through the existing participant-session lifecycle.

**Current State:** Task state management is implemented for interaction control, but automatic session-level reset remains a future improvement.

**Proposed Mitigation:** Reset the active task when a new participant session starts and verify behaviour across consecutive sessions.

---

## 12. Research and Methodological Relevance

### 12.1 Researcher-Informed Iterative Development

This iteration demonstrates how observations made during evaluation can inform subsequent prototype refinement.

The researcher identified an interaction limitation, considered its practical implications, designed a technical solution, implemented the change, and tested its functionality in the target XR environment.

The refinement therefore reflects an iterative development process informed by real interaction experience.

### 12.2 Relationship to the Main Research Question

The project's main research question concerns the design and evaluation of an adaptive LLM-based AI learning companion that supports meaningful learning interactions in XR environments.

This iteration contributes primarily to the design aspect of that question.

It demonstrates how contextual information can be transferred between an XR task interface and an LLM-based conversational system.

The implementation also illustrates the importance of balancing contextual assistance with learner control.

### 12.3 Relationship to RQ1: Design and Implementation

The iteration provides a concrete example of integrating task-based learning content into an adaptive conversational AI architecture.

It demonstrates:

- User-controlled contextual activation
- Unity-to-backend context transmission
- Prompt-level contextual integration
- Separation of navigation and task state
- Compatibility with multiple tutoring styles

### 12.4 Relationship to RQ2: Usability and User Experience

The design was motivated by a researcher-observed interaction difficulty.

The implementation was intended to reduce unnecessary scenario explanation and support more direct interaction.

However, no separate formal usability evaluation was conducted to quantify the impact of this refinement.

Therefore, the iteration should be discussed as a usability-oriented design improvement rather than evidence of measured usability improvement.

### 12.5 Relationship to RQ3: Tutoring Styles

The refinement was designed to work with Supportive, Directive, and Socratic tutoring styles.

Task context provides information about what the learner is discussing, while the tutoring-style prompt influences how the AI responds.

This distinction is relevant to the design of flexible learning companions that support different pedagogical interaction approaches.

---

## 13. Evaluation Timing and Validity Considerations

This feature was developed during the final evaluation phase in response to the researcher's observations.

It is important to distinguish the participant evaluation configuration from the later refined prototype.

The six formal participant evaluation sessions should not automatically be treated as evaluations of the completed task-activation feature.

Similarly, the subsequent functional tests should not be presented as equivalent to formal participant usability testing.

This distinction supports transparent reporting of the development timeline and the evidence associated with each prototype version.

The following validity considerations remain relevant:

**Internal Validity:** The implementation was not evaluated through a controlled comparison between manual scenario explanation and automatic context transfer.

**Construct Validity:** Successful context transmission and relevant AI responses demonstrate technical functionality, but do not directly measure usability, cognitive workload, or learning effectiveness.

**External Validity:** The feature was tested within the project's XR prototype and target hardware. Its performance in other applications, devices, or learning environments was not established.

**Researcher Bias:** The decision was informed by the researcher's direct observations and interpretation. The rationale should therefore be distinguished from independently measured participant outcomes.

---

## 14. Remaining Limitations and Future Improvements

Although the implementation functioned during testing, several limitations remain.

### 14.1 Context Carryover

Previous conversation messages may influence later interactions even after the active task is changed or deactivated.

A future improvement could introduce task-specific conversation boundaries.

### 14.2 Session-Level State Reset

The active task should be reset when a new participant session begins.

This would help prevent unintended task-state carryover between users.

### 14.3 Prompt Length and Token Usage

Transmitting complete task descriptions increases the contextual information included in LLM requests.

Future optimization could examine shorter structured scenario representations or task identifiers with server-side context retrieval.

### 14.4 Formal Usability Comparison

A future study could compare the original manual scenario-explanation process with the new automatic task-context mechanism.

Potential measures include:

- Time required to begin a scenario-based interaction
- Number of clarification requests
- Perceived interaction effort
- Task completion
- User satisfaction
- Cognitive workload

### 14.5 Contextual Reliability

Additional testing could examine whether the AI consistently distinguishes task-related questions from unrelated questions across longer conversations.

---

## 15. Outcome and Conclusion

Iteration 26 introduced a user-controlled mechanism for connecting the Task Guidance Panel with the contextual understanding of the LLM-based AI companion.

The refinement was motivated by a practical interaction problem observed by the researcher during the final user evaluation phase.

The original interaction required learners to explain task scenarios manually, even though the scenarios were already visible inside the XR application.

The implemented solution allowed learners to activate a task explicitly, automatically transmit its scenario to the backend, and ask shorter questions without repeatedly providing the complete background.

The design also preserved independent task navigation, optional task deactivation, general conversation, and the existing tutoring-style mechanisms.

Functional testing in the Meta Quest 3S and backend logs confirmed that task context could be transmitted and used in relevant AI responses.

The iteration illustrates an important design consideration for LLM-based XR learning companions: **contextual awareness should reduce unnecessary learner effort while preserving learner control over the interaction.**

However, the refinement's effects on usability, engagement, workload, and learning outcomes remain subjects for future formal evaluation.

---

## 16. Implementation Files and Components

| File or Component | Role in Iteration 26 |
|---|---|
| `TaskGuidanceManager.cs` | Tracks displayed and active tasks, controls activation and button labels |
| `LLMManager.cs` | Retrieves and transmits the active scenario through the conversation request |
| `server.js` | Receives task context and incorporates it into LLM instructions |
| `TaskGuidancePanel` | Displays the instruction page and six learning tasks |
| `UseThisTaskButton` | Allows explicit task activation and deactivation |
| `PreviousButton` | Navigates to the previous task page |
| `NextButton` | Navigates to the next task page |
| `AvatarEyeBlink.cs` | Not part of this iteration; documented separately in Iteration 27 |

**Development Stage:** Final evaluation-phase refinement

**Implementation Status:** Implemented and functionally tested

**Target Platform:** Meta Quest 3S

**Formal Post-Refinement Participant Evaluation:** Not conducted

**Next Documented Iteration:** Iteration 27, Natural Avatar Eye Blinking and XR Validation
