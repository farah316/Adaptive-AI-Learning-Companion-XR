# Development Log: AI Companion Avatar, Animation, and XR Environment Refinement

**Development Period:** 7–9 September 2026  
**Project:** Designing and Evaluating an Adaptive LLM-Based AI Learning Companion in XR Learning Environments  
**Development Platform:** Unity 6.5  
**Target Device:** Meta Quest 3S

---

## Overview

During 7–9 September 2026, development focused on replacing the earlier placeholder representation of the AI companion with a humanoid avatar, configuring the avatar for use in Unity, adding a natural idle animation, refining the visual environment, and validating the updated prototype on the Meta Quest 3S.

This development period mainly addressed the **embodiment and XR presentation layer** of the prototype.

At this stage, LLM-based conversation, voice interaction, pedagogical interaction styles, and adaptive behaviour have not yet been integrated into the avatar.

---

# 7 September 2026 — AI Companion Avatar Integration

## 1. Moving from a Placeholder to a Humanoid Companion

The earlier XR prototype used a simple placeholder object to represent the future AI learning companion.

The next development objective was to introduce a humanoid character that could serve as the embodied visual representation of the companion inside the XR learning environment.

A professional-looking female humanoid avatar was selected for the current prototype.

The current appearance includes:

- a realistic humanoid representation,
- dark hair,
- a black professional suit,
- a white shirt,
- a neutral professional visual style.

The current appearance is a prototype design choice and has not yet been evaluated with learners.

---

## 2. Avatar Source and Creation

The avatar was created using **MetaPerson by Avatar SDK**, a web-based avatar creation platform.

Source:

[MetaPerson by Avatar SDK](https://metaperson.avatarsdk.com/)

MetaPerson was used to create the visual representation of the AI learning companion before the resulting character model was exported for integration into Unity.

The objective was not to create the 3D character model manually from scratch, but to establish a suitable humanoid representation that could later be connected to the conversational and pedagogical components of the thesis prototype.

---

## 3. Avatar Import into Unity

The exported avatar was imported into the Unity project as an FBX model.

Current asset location:

`Assets/AI_Companion/Avatar/model.fbx`

The imported model contains separate character components including:

- `AvatarBody`
- `AvatarEyelashes`
- `AvatarHead`
- left and right eyeballs,
- teeth,
- hair,
- clothing,
- other character components.

---

## 4. Initial Material and Texture Problem

After the initial FBX import, the avatar did not render with its intended appearance.

The character appeared largely grey because the materials and textures associated with the imported model had not yet been correctly extracted and mapped in Unity.

This required additional configuration through the Model Import Settings.

---

## 5. Extracting Avatar Textures and Materials

The material issue was addressed using the model's **Materials** import settings.

The following operations were performed:

1. `Extract Textures...` was used to extract the textures associated with the model.
2. `Extract Materials...` was used to extract the embedded materials.
3. The extracted materials were mapped to the corresponding avatar components.

The resulting material setup included materials such as:

- `AvatarBody`
- `AvatarEyelashes`
- `AvatarHead`
- `AvatarLeftEyeball`
- `AvatarRightEyeball`

After the extraction and material mapping process, the avatar rendered correctly with its intended skin, hair, facial, eye, and clothing appearance.

**Problem:** Avatar initially appeared grey/untextured.  
**Resolution:** Embedded textures and materials were extracted and correctly mapped in Unity.  
**Status:** Resolved.

---

## 6. Avatar Placement

The configured humanoid avatar was placed on the dedicated AI companion platform inside the pavilion.

Current scene transform:

- **Position:** `(0, 0.2, 3.8)`
- **Rotation:** `(0, 180, 0)`
- **Scale:** `(1, 1, 1)`

The avatar was oriented toward the learner-facing area of the pavilion.

At this point, the humanoid avatar successfully replaced the earlier visual placeholder, but it still required animation to avoid appearing as a static character.

---

# 8 September 2026 — Humanoid Animation Development

## 7. Selecting an Idle Animation

The next objective was to give the AI companion a natural stationary behaviour.

A **Standing Idle** animation was selected from Mixamo.

The animation was chosen because the companion is currently intended to remain at its platform rather than walk around the environment.

The animation was imported into:

`Assets/AI_Companion/Animations/Standing Idle.fbx`

---

## 8. Humanoid Rig Configuration

The imported Standing Idle animation was configured using Unity's Humanoid animation system.

The Rig settings were configured as:

- **Animation Type:** `Humanoid`
- **Avatar Definition:** `Create From This Model`

The humanoid bone mapping was successfully validated in Unity.

This allowed the imported animation to be retargeted to the MetaPerson avatar.

---

## 9. Animation Loop Configuration

The Standing Idle clip is approximately six seconds long and was configured to repeat continuously.

The following animation settings were used:

- `Loop Time` enabled
- `Loop Pose` enabled
- Root Transform Rotation → `Bake Into Pose`
- Root Transform Position (Y) → `Bake Into Pose`
- Root Transform Position (XZ) → `Bake Into Pose`

The purpose of these settings was to allow the body animation to loop while keeping the companion positioned at its designated platform.

---

## 10. Animator Controller

A dedicated Animator Controller was created:

`Assets/AI_Companion/Animations/AI_Companion_Animator.controller`

The Standing Idle animation was added as the default state.

Animator state flow:

`Entry → Standing Idle`

The scene avatar's Animator component was configured with:

- **Controller:** `AI_Companion_Animator`
- **Avatar:** `modelAvatar`

The companion could then perform the Standing Idle animation continuously instead of remaining in a T-pose.

**Previous state:** Static/T-pose representation.  
**Implemented state:** Looping Standing Idle animation.  
**Status:** Completed.

---

# 9 September 2026 — Environment Refinement and Quest Validation

## 11. Vegetation Refinement

The visual environment surrounding the pavilion was further refined using additional trees and bushes.

Trees from the free **URP Tree Models** asset were used around the pavilion perimeter.

Bush assets from **Yughues Free Bushes** were also introduced into the surrounding outdoor area.

Vegetation was mainly positioned outside the central learning space to avoid obstructing the learner's view of the AI companion.

Variation in:

- position,
- rotation,
- scale

was used to make the environmental arrangement less repetitive.

---

## 12. Bush Material Compatibility Issue

After importing the bush assets, some materials did not initially render correctly in the current Universal Render Pipeline environment.

The affected vegetation appeared magenta, indicating a shader/material compatibility problem.

The materials were therefore adjusted to use a URP-compatible Lit shader.

The corresponding foliage textures were assigned to the materials, and Alpha Clipping was enabled where required for correct leaf rendering.

**Problem:** Imported foliage appeared magenta.  
**Cause:** Original material/shader compatibility with the current URP project.  
**Resolution:** Materials were configured with URP-compatible shaders and appropriate foliage textures.  
**Status:** Resolved.

---

## 13. Sky and Cloud Exploration

The existing sky setup provided a blue sky but did not provide the desired visible cloud appearance.

Because the pavilion contains an open roof, the sky forms a visible part of the learning environment.

Different approaches were therefore explored for introducing clouds.

A volumetric cloud solution was briefly tested. However, this approach introduced a shader-related problem and added unnecessary complexity for the current standalone Meta Quest prototype.

It was therefore not retained as the final solution.

This experiment helped establish that a lightweight skybox-based solution was more appropriate for the current prototype stage.

---

## 14. Final Skybox Selection

The free **Free Stylized Hand-Painted Skybox** asset package was imported as a lighter alternative.

The package contained several environmental sky materials, including cloudy, clear daytime, dawn, sunset, and nighttime variants.

Different cloudy materials were visually inspected in the XR environment.

`Cloudy02` was selected for the current scene.

The resulting environment provides:

- a bright daytime sky,
- visible white clouds,
- cloud visibility through the open pavilion roof,
- a cleaner outdoor atmosphere around the learning area.

The previous procedural sky material was retained as a backup rather than deleted.

**Final current skybox:** `Cloudy02`  
**Status:** Implemented.

---

## 15. Meta Quest 3S Build

After the avatar, animation, vegetation, and skybox changes were integrated, the updated prototype was prepared for physical-device testing.

Unity successfully detected the connected **Meta Quest 3S** as the run device.

The active thesis scene was:

`Scenes/XRLearningEnvironment`

The project was deployed using:

`Build And Run`

Unity completed the build successfully.

---

## 16. Headset Validation

The updated prototype was tested directly on the Meta Quest 3S.

The following elements were successfully verified in the headset:

- the XR learning environment loaded correctly,
- the pavilion rendered correctly,
- trees and bushes were visible,
- the cloudy skybox rendered correctly,
- the humanoid AI companion appeared at its intended position,
- the companion was no longer in a T-pose,
- the Standing Idle animation played correctly,
- the XR controllers were visible and tracked.

This represented an important prototype checkpoint because the embodied and animated companion was successfully running inside the intended standalone XR device.

---

## 17. Initial Grab Interaction Investigation

Following the successful headset test, initial work began on controller-based object interaction.

A temporary `TestObject` was prepared with:

- `Box Collider`
- `Rigidbody`
- `XR Grab Interactable`

The XR controller hierarchy also contains interaction components including:

- Poke Interactor,
- Near-Far Interactor,
- Teleport Interactor.

During the headset test, the controllers were visible and tracked successfully. However, grabbing the temporary object was not yet functioning as intended.

Therefore, grab interaction is **not considered a completed feature**.

**Controller tracking:** Working  
**Controller visibility:** Working  
**Object grabbing:** In progress

Further investigation of the controller interactor and selection configuration is required.

---

## 18. Planned Movable Conversation Interface

The temporary `TestObject` is currently being used only to investigate XR grab interaction.

Rather than introducing a fixed-question learning object, the planned interaction direction is to develop a **movable Conversation Panel** that supports the learner's free-form interaction with the AI learning companion.

The learner will not be restricted to predefined questions or topics. Instead, the learner will be able to ask their own educational questions, while the conversation interface displays the learner's input and the AI companion's response.

A possible interaction flow is:

`Learner speaks or enters a question → Learner input appears on the panel → AI companion generates a response → Companion response appears on the panel`

The panel is intended to function as a world-space interface inside the XR environment.

Planned information displayed on the panel may include:

- the learner's current or recent input,
- the AI companion's response,
- a small amount of recent conversation history,
- interaction status such as `Listening`, `Thinking`, or `Speaking`.

The panel is also intended to support XR spatial interaction.

The learner should be able to:

1. grab the panel,
2. reposition it within the XR learning environment,
3. place it at a comfortable viewing position,
4. release it and continue the learning conversation.

This concept is inspired by movable spatial interface windows commonly used in immersive XR systems.

The purpose of the grab interaction is therefore not to add an unrelated XR feature, but to allow the learner to control the placement of the conversation interface within the learning environment.

A possible implementation direction is:

`World Space Canvas → Conversation UI → Collider → Rigidbody → XR Grab Interactable`

The current `TestObject` may be used to validate the required grab interaction before the same interaction behaviour is applied to the conversation panel.

At this stage, the movable Conversation Panel remains a **planned design feature** and has not yet been implemented or evaluated.

No claim is currently made that this interface improves learning outcomes or usability. Its usefulness will need to be examined through later prototype testing and evaluation.
---

# Development Outcome: 7–9 September 2026

The main outcome of this three-day development period was the transition from a basic visual placeholder toward an **embodied and animated AI learning companion running inside the Meta Quest 3S XR environment**.

### Completed

- MetaPerson humanoid avatar created and integrated
- avatar materials and textures configured
- avatar positioned within the learning environment
- Humanoid animation rig configured
- Standing Idle animation integrated
- Animator Controller created
- vegetation surrounding the pavilion refined
- bush material compatibility issue resolved
- cloudy daytime skybox implemented
- updated prototype successfully built for Meta Quest 3S
- environment and animated avatar successfully validated in the headset
- XR controllers visible and tracked

### In Progress

- XR learning-object interaction

### Planned Next

- complete controller-based grab interaction
- create a world-space Conversation Panel
- make the Conversation Panel grabbable and repositionable
- display learner input and AI companion responses on the panel
- begin implementing free-form learner-companion conversation
- integrate LLM-based dialogue
- subsequently add voice interaction
- implement the Supportive, Directive, and Socratic interaction styles
- prepare the interaction for later user evaluation
