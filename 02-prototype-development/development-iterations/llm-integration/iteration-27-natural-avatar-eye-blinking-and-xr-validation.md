# Iteration 27: Natural Avatar Eye Blinking Based on Participant Feedback and XR Validation

## 1. Overview

Iteration 27 focused on improving the visual behaviour of the embodied AI learning companion by introducing automatic eye blinking.

The refinement was motivated by feedback received from a participant during the final user evaluation phase. The participant raised the issue of the avatar's eye blinking, drawing attention to the absence of natural eye movement and its potential contribution to a robotic appearance.

Following this feedback, the researcher reviewed the avatar's facial behaviour and identified an opportunity to improve its visual presentation without changing the existing conversational AI architecture.

The researcher decided to implement automatic eye blinking using the avatar's existing facial blend shapes and a dedicated Unity C# script.

The implementation introduced randomized blinking intervals, smooth eye-closing and eye-opening animations, and occasional double blinking.

The feature was subsequently tested in the Meta Quest 3S, where the researcher confirmed that automatic eye blinking was functioning.

This iteration demonstrates how participant feedback during evaluation informed a subsequent design and implementation refinement.

---

## 2. Context and Motivation

### 2.1 Participant Feedback During Final User Evaluation

During the final user evaluation process, one participant raised the issue of eye blinking in the embodied AI companion.

The feedback highlighted an aspect of the avatar's visual behaviour that had not been fully addressed in the earlier prototype.

Although the avatar supported conversational interaction, speech output, and other existing functionalities, its eyes did not exhibit spontaneous blinking.

The absence of blinking could contribute to an unnatural or robotic visual impression during face-to-face interaction in XR.

The participant's observation therefore provided a practical reason to reconsider the avatar's facial animation.

This feedback was treated as a qualitative design input rather than a quantitatively measured usability problem.

### 2.2 Researcher Interpretation

Following the participant's feedback, the researcher examined the avatar's visual behaviour and considered how the absence of blinking might affect the interaction experience.

In an XR learning environment, the avatar is not simply a graphical representation of the AI system. It is also the visible conversational interface through which learners interact with the companion.

Consequently, its facial behaviour may influence how learners perceive the interaction.

The researcher considered that adding basic spontaneous facial movement could help reduce the impression of a static or mechanical avatar.

However, the objective was not to reproduce human facial behaviour perfectly or to claim that eye blinking would automatically improve learning outcomes.

Instead, the refinement aimed to address a specific visual limitation identified during the evaluation process.

### 2.3 Identified Design Problem

The existing avatar did not blink automatically.

Its eyes remained visually static unless their facial controls were manually adjusted.

This created a mismatch between the avatar's conversational capabilities and its limited spontaneous facial movement.

The central design problem was therefore:

**How can natural-looking eye blinking be introduced into the existing XR avatar without replacing the model or disrupting its established speech and interaction functionality?**

---

## 3. Design Objectives

The following objectives guided the implementation:

1. Respond to the participant's feedback about the avatar's eye blinking.
2. Reduce the appearance of static or robotic facial behaviour.
3. Introduce automatic eye blinking without requiring learner interaction.
4. Reuse the existing avatar model and facial controls.
5. Avoid modifying the established LLM conversation system.
6. Preserve existing speech and audio-related functionality.
7. Introduce variation in blinking frequency to avoid obvious repetition.
8. Keep the implementation modular and independently configurable.
9. Validate the feature directly in the Meta Quest 3S.
10. Document the refinement as a participant-feedback-informed development iteration.

---

## 4. Design Decisions and Justification

### 4.1 Decision 1: Introduce Automatic Eye Blinking

**Problem**

The avatar's eyes remained static during interaction.

Participant feedback brought attention to the missing eye-blinking behaviour and its possible contribution to a robotic visual appearance.

**Design Decision**

Introduce automatic eye blinking that operates independently of learner questions and AI responses.

**Justification**

Blinking is a basic form of spontaneous facial movement.

Adding this behaviour was considered a practical way to address the identified visual limitation without redesigning the avatar or changing the conversational interface.

The intention was to improve the avatar's visual behaviour, not to establish a measured improvement in perceived realism.

### 4.2 Decision 2: Reuse Existing Facial Blend Shapes

**Problem**

Introducing eye blinking through a new avatar model or additional animation assets could increase development complexity and create compatibility problems.

**Design Decision**

Investigate whether the existing avatar already supported eye-closing facial deformation.

**Technical Investigation**

The researcher inspected the avatar hierarchy in Unity and identified the `AvatarHead` Skinned Mesh Renderer.

The renderer contained two relevant blend shapes:

- `eyeBlinkLeft`
- `eyeBlinkRight`

**Justification**

Using existing blend shapes avoided replacing the avatar and reduced the number of changes required.

It also allowed blinking to be implemented through direct control of facial deformation weights.

### 4.3 Decision 3: Implement Blinking in a Separate Script

**Problem**

The avatar already had established interaction and speech-related components.

Adding blinking logic directly to those systems could increase code coupling and create unnecessary integration risks.

**Design Decision**

Create a dedicated `AvatarEyeBlink.cs` MonoBehaviour.

**Justification**

A separate script provides modularity, allows independent configuration, and simplifies debugging.

The blinking feature can operate without modifying the LLM request pipeline or tutoring-style selection.

### 4.4 Decision 4: Use Randomized Blink Intervals

**Problem**

Blinking at a fixed interval could appear repetitive and mechanical.

**Design Decision**

Use randomized intervals between successive blinks.

**Technical Implementation**

The script uses `Random.Range()` to select a delay between the configured minimum and maximum blink intervals.

**Justification**

Introducing timing variation reduces obvious repetition and supports the intended natural
